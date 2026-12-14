using SplitBill.Api.Entities;

namespace SplitBill.Api.Repositories;

public interface IGroupRepository
{
    Task<List<Group>> GetAllAsync();
    Task<Group?> GetByIdAsync(int id);
    void Add(Group group);
    void Remove(Group group);
    Task SaveChangesAsync();
    Task<bool> DeleteWithAllDataAsync(int id);
}