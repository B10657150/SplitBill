using System.ComponentModel.DataAnnotations;

namespace SplitBill.Shared.Dtos;
public record ExpenseShareResponse(int MemberId, string MemberName, decimal ShareAmount);

public record ExpenseResponse(
    int Id,
    string Description,
    string Currency,
    decimal OriginalAmount,
    decimal ExchangeRate,
    DateOnly RateDate,
    decimal Amount,
    MemberResponse PaidBy,
    DateTime SpentAt,
    IReadOnlyList<ExpenseShareResponse> Shares);

public record CustomShareInput(
    [Required] int? MemberId,
    [Range(typeof(decimal), "0.01", "100000000")] decimal Amount);

public record CreateExpenseRequest(
    [Required, StringLength(200)]
    string Description,

    [Range(typeof(decimal), "0.01", "100000000")]
    decimal OriginalAmount,

    [Required, RegularExpression("^[A-Za-z]{3}$", ErrorMessage = "幣別必須是 3 個英文字母，例如 TWD、KRW")]
    string Currency,

    [Required]
    int? PaidByMemberId,

    [Required]
    DateTimeOffset? SpentAt,

    List<int>? ParticipantMemberIds,

    List<CustomShareInput>? CustomShares);