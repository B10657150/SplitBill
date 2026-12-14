using System.ComponentModel.DataAnnotations;

namespace SplitBill.Shared.Dtos;

public record CreateGroupRequest([Required, StringLength(100)] string Name);

public record UpdateGroupRequest([Required, StringLength(100)] string Name);

public record MemberResponse(int Id, string Name);

public record GroupResponse(
    int Id,
    string Name,
    DateTime CreatedAt,
    IReadOnlyList<MemberResponse> Members);