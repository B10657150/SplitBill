using Microsoft.EntityFrameworkCore;
using SplitBill.Api.Data;
using SplitBill.Api.Entities;

namespace SplitBill.Api.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly SplitBillDbContext _db;

    public ExpenseRepository(SplitBillDbContext db)
    {
        _db = db;
    }

    public Task<bool> GroupExistsAsync(int groupId) =>
        _db.Groups.AnyAsync(g => g.Id == groupId);

    public Task<List<Member>> GetMembersAsync(int groupId) =>
        _db.Members
           .Where(m => m.GroupId == groupId)
           .OrderBy(m => m.Id)
           .ToListAsync();

    public Task<List<Expense>> GetByGroupAsync(int groupId) =>
        _db.Expenses
           .Where(e => e.GroupId == groupId)
           .Include(e => e.PaidBy)
           .Include(e => e.Shares).ThenInclude(s => s.Member)
           .AsNoTracking()
           .OrderByDescending(e => e.SpentAt)
           .ThenByDescending(e => e.Id)
           .ToListAsync();

    public Task<Expense?> GetAsync(int groupId, int expenseId) =>
        _db.Expenses
           .Include(e => e.PaidBy)
           .Include(e => e.Shares).ThenInclude(s => s.Member)
           .FirstOrDefaultAsync(e => e.Id == expenseId && e.GroupId == groupId);

    public Task<Dictionary<int, decimal>> GetPaidTotalsAsync(int groupId) =>
        _db.Expenses
           .Where(e => e.GroupId == groupId)
           .GroupBy(e => e.PaidByMemberId)
           .Select(g => new { MemberId = g.Key, Total = g.Sum(e => e.Amount) })
           .ToDictionaryAsync(x => x.MemberId, x => x.Total);

    public Task<Dictionary<int, decimal>> GetOwedTotalsAsync(int groupId) =>
        _db.ExpenseShares
           .Where(s => s.Expense.GroupId == groupId)
           .GroupBy(s => s.MemberId)
           .Select(g => new { MemberId = g.Key, Total = g.Sum(s => s.ShareAmount) })
           .ToDictionaryAsync(x => x.MemberId, x => x.Total);

    public void Add(Expense expense) => _db.Expenses.Add(expense);

    public void Remove(Expense expense) => _db.Expenses.Remove(expense);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}