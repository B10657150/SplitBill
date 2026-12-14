using SplitBill.Api.Entities;

namespace SplitBill.Api.Repositories;

public interface IMemberRepository
{
    Task<bool> GroupExistsAsync(int groupId);
    Task<bool> NameExistsAsync(int groupId, string name, int? excludeMemberId = null);
    Task<Member?> GetAsync(int groupId, int memberId);
    Task<bool> HasExpensesAsync(int memberId);
    void Add(Member member);
    void Remove(Member member);
    Task SaveChangesAsync();
}