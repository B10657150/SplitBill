using SplitBill.Api.Dtos;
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
        if (!await _repository.GroupExistsAsync(groupId))
            return Result<GroupBalanceResponse>.NotFound("找不到群組");

        var members = await _repository.GetMembersAsync(groupId);
        var paidTotals = await _repository.GetPaidTotalsAsync(groupId);
        var owedTotals = await _repository.GetOwedTotalsAsync(groupId);

        var balances = BalanceCalculator.Calculate(members, paidTotals, owedTotals);

        var response = new GroupBalanceResponse(
            groupId,
            paidTotals.Values.Sum(),
            balances
                .Select(b => new MemberBalanceResponse(b.MemberId, b.MemberName, b.Paid, b.Owed, b.Net))
                .ToList());

        return Result<GroupBalanceResponse>.Success(response);
    }
}