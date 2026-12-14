using SplitBill.Shared.Dtos;

namespace SplitBill.Api.Services;

public interface IGroupService
{
    Task<List<GroupResponse>> GetAllAsync();
    Task<GroupResponse?> GetByIdAsync(int id);
    Task<GroupResponse> CreateAsync(CreateGroupRequest request);
    Task<GroupResponse?> UpdateAsync(int id, UpdateGroupRequest request);
    Task<bool> DeleteAsync(int id);
}