using SplitBill.Shared.Dtos;
using SplitBill.Api.Repositories;

namespace SplitBill.Api.Services;

public class BalanceService : IBalanceService
{
    private readonly IExpenseRepository _repository;

    public BalanceService(IExpenseRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<GroupBalanceResponse>> GetBalancesAsync(int groupId)
    {
        var data = await LoadAsync(groupId);
        if (data is null)
            return Result<GroupBalanceResponse>.NotFound("找不到群組");

        var response = new GroupBalanceResponse(
            groupId,
            data.Value.TotalSpent,
            data.Value.Balances
                .Select(b => new MemberBalanceResponse(b.MemberId, b.MemberName, b.Paid, b.Owed, b.Net))
                .ToList());

        return Result<GroupBalanceResponse>.Success(response);
    }

    public async Task<Result<SettlementResponse>> GetSettlementsAsync(int groupId)
    {
        var data = await LoadAsync(groupId);
        if (data is null)
            return Result<SettlementResponse>.NotFound("找不到群組");

        var transfers = SettlementCalculator.Calculate(data.Value.Balances);

        var response = new SettlementResponse(
            groupId,
            transfers
                .Select(t => new TransferResponse(
                    t.FromMemberId, t.FromMemberName,
                    t.ToMemberId, t.ToMemberName,
                    t.Amount))
                .ToList());

        return Result<SettlementResponse>.Success(response);
    }

    private async Task<(IReadOnlyList<MemberBalance> Balances, decimal TotalSpent)?> LoadAsync(int groupId)
    {
        if (!await _repository.GroupExistsAsync(groupId))
            return null;

        var members = await _repository.GetMembersAsync(groupId);
        var paidTotals = await _repository.GetPaidTotalsAsync(groupId);
        var owedTotals = await _repository.GetOwedTotalsAsync(groupId);

        var balances = BalanceCalculator.Calculate(members, paidTotals, owedTotals);
        return (balances, paidTotals.Values.Sum());
    }
}