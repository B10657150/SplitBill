using Microsoft.EntityFrameworkCore;
using SplitBill.Api.Data;
using SplitBill.Api.Entities;

namespace SplitBill.Api.Repositories;

public class GroupRepository : IGroupRepository
{
    private readonly SplitBillDbContext _db;

    public GroupRepository(SplitBillDbContext db)
    {
        _db = db;
    }

    public Task<List<Group>> GetAllAsync() =>
        _db.Groups
           .Include(g => g.Members)
           .AsNoTracking()
           .OrderBy(g => g.Id)
           .ToListAsync();

    public Task<Group?> GetByIdAsync(int id) =>
        _db.Groups
           .Include(g => g.Members)
           .FirstOrDefaultAsync(g => g.Id == id);

    public void Add(Group group) => _db.Groups.Add(group);

    public void Remove(Group group) => _db.Groups.Remove(group);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
    public async Task<bool> DeleteWithAllDataAsync(int id)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        await _db.ExpenseShares.Where(s => s.Expense.GroupId == id).ExecuteDeleteAsync();
        await _db.Expenses.Where(e => e.GroupId == id).ExecuteDeleteAsync();
        var deleted = await _db.Groups.Where(g => g.Id == id).ExecuteDeleteAsync();

        await transaction.CommitAsync();
        return deleted > 0;
    }

}