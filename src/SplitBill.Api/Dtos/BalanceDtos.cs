namespace SplitBill.Api.Dtos;

public record MemberBalanceResponse(
    int MemberId,
    string MemberName,
    decimal Paid,
    decimal Owed,
    decimal Net);

public record GroupBalanceResponse(
    int GroupId,
    decimal TotalSpent,
    IReadOnlyList<MemberBalanceResponse> Balances);