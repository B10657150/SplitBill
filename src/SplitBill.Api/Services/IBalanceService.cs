using SplitBill.Api.Dtos;

namespace SplitBill.Api.Services;

public interface IBalanceService
{
    Task<Result<GroupBalanceResponse>> GetBalancesAsync(int groupId);
}