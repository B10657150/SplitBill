using Microsoft.EntityFrameworkCore;
using SplitBill.Api.Data;
using SplitBill.Api.Entities;

namespace SplitBill.Api.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly SplitBillDbContext _db;

    public MemberRepository(SplitBillDbContext db)
    {
        _db = db;
    }

    public Task<bool> GroupExistsAsync(int groupId) =>
        _db.Groups.AnyAsync(g => g.Id == groupId);

    public Task<bool> NameExistsAsync(int groupId, string name, int? excludeMemberId = null) =>
    _db.Members.AnyAsync(m =>
        m.GroupId == groupId &&
        m.Name == name &&
        (excludeMemberId == null || m.Id != excludeMemberId));
    public Task<Member?> GetAsync(int groupId, int memberId) =>
        _db.Members.FirstOrDefaultAsync(m => m.Id == memberId && m.GroupId == groupId);

    public async Task<bool> HasExpensesAsync(int memberId) =>
        await _db.Expenses.AnyAsync(e => e.PaidByMemberId == memberId)
        || await _db.ExpenseShares.AnyAsync(s => s.MemberId == memberId);

    public void Add(Member member) => _db.Members.Add(member);

    public void Remove(Member member) => _db.Members.Remove(member);

    public Task SaveChangesAsync() => _db.SaveChangesAsync();
}