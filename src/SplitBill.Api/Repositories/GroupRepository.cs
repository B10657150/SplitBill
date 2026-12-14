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
}