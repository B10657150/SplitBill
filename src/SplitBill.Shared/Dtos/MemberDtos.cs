using System.ComponentModel.DataAnnotations;

namespace SplitBill.Shared.Dtos;

public record CreateMemberRequest([Required, StringLength(50)] string Name);
public record UpdateMemberRequest([Required, StringLength(50)] string Name);