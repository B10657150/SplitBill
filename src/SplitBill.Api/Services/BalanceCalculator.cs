using SplitBill.Api.Entities;

namespace SplitBill.Api.Services;

public record MemberBalance(int MemberId, string MemberName, decimal Paid, decimal Owed, decimal Net);

public static class BalanceCalculator
{
    /// <summary>
    /// 計算每位成員的餘額。沒有任何支出紀錄的成員也會列出，餘額為 0。
    /// 結果依餘額由大到小排序（應該拿錢的人在前面）。
    /// </summary>
    public static IReadOnlyList<MemberBalance> Calculate(
        IEnumerable<Member> members,
        IReadOnlyDictionary<int, decimal> paidTotals,
        IReadOnlyDictionary<int, decimal> owedTotals)
    {
        return members
            .Select(m =>
            {
                var paid = paidTotals.GetValueOrDefault(m.Id);
                var owed = owedTotals.GetValueOrDefault(m.Id);
                return new MemberBalance(m.Id, m.Name, paid, owed, paid - owed);
            })
            .OrderByDescending(b => b.Net)
            .ThenBy(b => b.MemberId)
            .ToList();
    }
}