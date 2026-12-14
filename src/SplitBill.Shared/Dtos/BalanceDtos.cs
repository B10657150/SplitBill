namespace SplitBill.Shared.Dtos;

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

public record TransferResponse(
    int FromMemberId,
    string FromMemberName,
    int ToMemberId,
    string ToMemberName,
    decimal Amount);

public record SettlementResponse(
    int GroupId,
    IReadOnlyList<TransferResponse> Transfers);