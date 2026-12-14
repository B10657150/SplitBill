using SplitBill.Api.Entities;

namespace SplitBill.Api.Repositories;

public interface IExpenseRepository
{
    Task<bool> GroupExistsAsync(int groupId);
    Task<List<Member>> GetMembersAsync(int groupId);
    Task<List<Expense>> GetByGroupAsync(int groupId);
    Task<Expense?> GetAsync(int groupId, int expenseId);
    void Add(Expense expense);
    void Remove(Expense expense);
    Task SaveChangesAsync();
    Task<Dictionary<int, decimal>> GetPaidTotalsAsync(int groupId);
Task<Dictionary<int, decimal>> GetOwedTotalsAsync(int groupId);
}