using SplitBill.Shared.Dtos;
using SplitBill.Api.Entities;
using SplitBill.Api.Repositories;
using SplitBill.Api.Services.ExchangeRates;

namespace SplitBill.Api.Services;

public class ExpenseService : IExpenseService
{
    private static readonly TimeZoneInfo TaipeiTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Asia/Taipei");

    private readonly IExpenseRepository _repository;
    private readonly IExchangeRateProvider _rateProvider;

    public ExpenseService(IExpenseRepository repository, IExchangeRateProvider rateProvider)
    {
        _repository = repository;
        _rateProvider = rateProvider;
    }

    public async Task<Result<List<ExpenseResponse>>> GetByGroupAsync(int groupId)
    {
        if (!await _repository.GroupExistsAsync(groupId))
            return Result<List<ExpenseResponse>>.NotFound("找不到群組");

        var expenses = await _repository.GetByGroupAsync(groupId);
        return Result<List<ExpenseResponse>>.Success(expenses.Select(ToResponse).ToList());
    }

    public async Task<Result<ExpenseResponse>> GetAsync(int groupId, int expenseId)
    {
        var expense = await _repository.GetAsync(groupId, expenseId);
        return expense is null
            ? Result<ExpenseResponse>.NotFound("找不到支出")
            : Result<ExpenseResponse>.Success(ToResponse(expense));
    }

    public async Task<Result<ExpenseResponse>> CreateAsync(
    int groupId, CreateExpenseRequest request, CancellationToken ct = default)
    {
        // 1. 檢查群組和付款人
        if (!await _repository.GroupExistsAsync(groupId))
            return Result<ExpenseResponse>.NotFound("找不到群組");

        var members = await _repository.GetMembersAsync(groupId);
        var memberIds = members.Select(m => m.Id).ToHashSet();

        var paidById = request.PaidByMemberId!.Value;
        if (!memberIds.Contains(paidById))
            return Result<ExpenseResponse>.Validation("付款人不是這個群組的成員");

        // 2. 決定每個人的分攤比例
        var hasParticipants = request.ParticipantMemberIds is { Count: > 0 };
        var hasCustomShares = request.CustomShares is { Count: > 0 };

        if (hasParticipants && hasCustomShares)
            return Result<ExpenseResponse>.Validation("participantMemberIds 和 customShares 只能擇一填寫");

        List<(int MemberId, decimal Weight)> allocations;

        if (hasCustomShares)
        {
            var customShares = request.CustomShares!;

            var duplicateIds = customShares
                .GroupBy(s => s.MemberId!.Value)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();
            if (duplicateIds.Count > 0)
                return Result<ExpenseResponse>.Validation(
                    $"分攤成員重複：{string.Join(", ", duplicateIds)}");

            var customTotal = customShares.Sum(s => s.Amount);
            if (customTotal != request.OriginalAmount)
                return Result<ExpenseResponse>.Validation(
                    $"分攤金額合計 {customTotal} 與總金額 {request.OriginalAmount} 不符");

            allocations = customShares
                .Select(s => (s.MemberId!.Value, s.Amount))
                .OrderBy(a => a.Item1)
                .ToList();
        }
        else
        {
            var participantIds = hasParticipants
                ? request.ParticipantMemberIds!.Distinct()
                : memberIds;

            allocations = participantIds
                .OrderBy(id => id)
                .Select(id => (id, 1m))
                .ToList();
        }

        if (allocations.Count == 0)
            return Result<ExpenseResponse>.Validation("群組內還沒有成員");

        var invalidIds = allocations
            .Select(a => a.MemberId)
            .Where(id => !memberIds.Contains(id))
            .ToList();
        if (invalidIds.Count > 0)
            return Result<ExpenseResponse>.Validation(
                $"以下成員不屬於這個群組：{string.Join(", ", invalidIds)}");

        // 3. 用消費時間的台灣日期查匯率
        var spentAt = request.SpentAt!.Value;
        var rateDate = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(spentAt, TaipeiTimeZone).DateTime);
        var currency = request.Currency.Trim().ToUpperInvariant();

        var quote = await _rateProvider.GetRateAsync(currency, rateDate, ct);
        if (quote is null)
            return Result<ExpenseResponse>.Unavailable(
                $"無法取得 {currency} 在 {rateDate:yyyy-MM-dd} 的匯率，請確認幣別是否正確，或稍後再試");

        // 4. 換算成台幣
        var amountTwd = CurrencyConverter.ToTwd(request.OriginalAmount, quote.Rate);
        if (amountTwd <= 0)
            return Result<ExpenseResponse>.Validation("換算成台幣後不到 1 元，無法分攤");

        // 5. 依比例分攤台幣（平均分攤時比例都是 1）
        var shareAmounts = ProportionalSplitter.Split(
            amountTwd,
            allocations.Select(a => a.Weight).ToList());

        // 6. 建立支出
        var expense = new Expense
        {
            GroupId = groupId,
            Description = request.Description.Trim(),
            Currency = currency,
            OriginalAmount = request.OriginalAmount,
            ExchangeRate = quote.Rate,
            RateDate = quote.RateDate,
            Amount = amountTwd,
            PaidByMemberId = paidById,
            SpentAt = spentAt.UtcDateTime,
            Shares = allocations
                .Select((a, i) => new ExpenseShare
                {
                    MemberId = a.MemberId,
                    ShareAmount = shareAmounts[i]
                })
                .ToList()
        };

        _repository.Add(expense);
        await _repository.SaveChangesAsync();

        return Result<ExpenseResponse>.Success(ToResponse(expense));
    }

    public async Task<Result<bool>> DeleteAsync(int groupId, int expenseId)
    {
        var expense = await _repository.GetAsync(groupId, expenseId);
        if (expense is null)
            return Result<bool>.NotFound("找不到支出");

        _repository.Remove(expense);
        await _repository.SaveChangesAsync();
        return Result<bool>.Success(true);
    }

    private static ExpenseResponse ToResponse(Expense e) =>
        new(e.Id,
            e.Description,
            e.Currency,
            e.OriginalAmount,
            e.ExchangeRate,
            e.RateDate,
            e.Amount,
            new MemberResponse(e.PaidBy.Id, e.PaidBy.Name),
            e.SpentAt,
            e.Shares
             .OrderBy(s => s.MemberId)
             .Select(s => new ExpenseShareResponse(s.MemberId, s.Member.Name, s.ShareAmount))
             .ToList());
}