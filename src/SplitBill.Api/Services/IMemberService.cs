using SplitBill.Shared.Dtos;

namespace SplitBill.Api.Services;

public interface IMemberService
{
    Task<Result<MemberResponse>> GetAsync(int groupId, int memberId);
    Task<Result<MemberResponse>> CreateAsync(int groupId, CreateMemberRequest request);
    Task<Result<bool>> DeleteAsync(int groupId, int memberId);
    Task<Result<MemberResponse>> UpdateAsync(int groupId, int memberId, UpdateMemberRequest request);
}