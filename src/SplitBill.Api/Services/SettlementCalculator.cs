namespace SplitBill.Api.Services;

public record Transfer(
    int FromMemberId,
    string FromMemberName,
    int ToMemberId,
    string ToMemberName,
    decimal Amount);

public static class SettlementCalculator
{
    /// <summary>
    /// 依照每個人的餘額，產生轉帳建議。
    /// 欠最多的人轉給應拿最多的人，N 個人最多產生 N - 1 筆轉帳。
    /// </summary>
    public static IReadOnlyList<Transfer> Calculate(IEnumerable<MemberBalance> balances)
    {
        var list = balances.ToList();

        if (list.Sum(b => b.Net) != 0)
            throw new ArgumentException("所有人的餘額加總必須為 0", nameof(balances));

        var creditors = list
            .Where(b => b.Net > 0)
            .OrderByDescending(b => b.Net)
            .ThenBy(b => b.MemberId)
            .Select(b => new Party(b, b.Net))
            .ToList();

        var debtors = list
            .Where(b => b.Net < 0)
            .OrderBy(b => b.Net)              // 負越多排越前面
            .ThenBy(b => b.MemberId)
            .Select(b => new Party(b, -b.Net))
            .ToList();

        var transfers = new List<Transfer>();
        int d = 0, c = 0;

        while (d < debtors.Count && c < creditors.Count)
        {
            var debtor = debtors[d];
            var creditor = creditors[c];
            var amount = Math.Min(debtor.Remaining, creditor.Remaining);

            transfers.Add(new Transfer(
                debtor.Balance.MemberId,
                debtor.Balance.MemberName,
                creditor.Balance.MemberId,
                creditor.Balance.MemberName,
                amount));

            debtor.Remaining -= amount;
            creditor.Remaining -= amount;

            if (debtor.Remaining == 0) d++;
            if (creditor.Remaining == 0) c++;
        }

        return transfers;
    }

    private sealed class Party
    {
        public MemberBalance Balance { get; }
        public decimal Remaining { get; set; }

        public Party(MemberBalance balance, decimal remaining)
        {
            Balance = balance;
            Remaining = remaining;
        }
    }
}