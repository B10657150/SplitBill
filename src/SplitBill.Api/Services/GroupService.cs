using SplitBill.Api.Dtos;
using SplitBill.Api.Entities;
using SplitBill.Api.Repositories;

namespace SplitBill.Api.Services;

public class GroupService : IGroupService
{
    private readonly IGroupRepository _repository;

    public GroupService(IGroupRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<GroupResponse>> GetAllAsync()
    {
        var groups = await _repository.GetAllAsync();
        return groups.Select(ToResponse).ToList();
    }

    public async Task<GroupResponse?> GetByIdAsync(int id)
    {
        var group = await _repository.GetByIdAsync(id);
        return group is null ? null : ToResponse(group);
    }

    public async Task<GroupResponse> CreateAsync(CreateGroupRequest request)
    {
        var group = new Group { Name = request.Name.Trim() };
        _repository.Add(group);
        await _repository.SaveChangesAsync();
        return ToResponse(group);
    }

    public async Task<GroupResponse?> UpdateAsync(int id, UpdateGroupRequest request)
    {
        var group = await _repository.GetByIdAsync(id);
        if (group is null) return null;

        group.Name = request.Name.Trim();
        await _repository.SaveChangesAsync();
        return ToResponse(group);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var group = await _repository.GetByIdAsync(id);
        if (group is null) return false;

        _repository.Remove(group);
        await _repository.SaveChangesAsync();
        return true;
    }

    private static GroupResponse ToResponse(Group group) =>
        new(group.Id,
            group.Name,
            group.CreatedAt,
            group.Members
                 .OrderBy(m => m.Id)
                 .Select(m => new MemberResponse(m.Id, m.Name))
                 .ToList());
}