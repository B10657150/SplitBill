namespace SplitBill.Api.Services;

public static class EqualSplitter
{
    public static IReadOnlyList<decimal> Split(decimal total, int count, int decimals = 0)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "分攤人數必須大於 0");

        return ProportionalSplitter.Split(total, Enumerable.Repeat(1m, count).ToList(), decimals);
    }
}