using SplitBill.Shared.Dtos;

namespace SplitBill.Api.Services;

public interface IExpenseService
{
    Task<Result<List<ExpenseResponse>>> GetByGroupAsync(int groupId);
    Task<Result<ExpenseResponse>> GetAsync(int groupId, int expenseId);
    Task<Result<ExpenseResponse>> CreateAsync(int groupId, CreateExpenseRequest request, CancellationToken ct = default);
    Task<Result<bool>> DeleteAsync(int groupId, int expenseId);
}