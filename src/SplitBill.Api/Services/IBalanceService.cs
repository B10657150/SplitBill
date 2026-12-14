using SplitBill.Shared.Dtos;

namespace SplitBill.Api.Services;

public interface IBalanceService
{
    Task<Result<GroupBalanceResponse>> GetBalancesAsync(int groupId);
    Task<Result<SettlementResponse>> GetSettlementsAsync(int groupId);
}