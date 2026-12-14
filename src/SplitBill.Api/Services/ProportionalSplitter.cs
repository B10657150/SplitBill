namespace SplitBill.Api.Services;

public static class ProportionalSplitter
{
    /// <summary>
    /// 依照比例分配總金額（最大餘數法）。
    /// 每人先拿無條件捨去的部分，剩下的零頭依小數部分由大到小分配，同分時排在前面的優先。
    /// 保證加總等於總金額。
    /// </summary>
    public static IReadOnlyList<decimal> Split(decimal total, IReadOnlyList<decimal> weights, int decimals = 0)
    {
        if (weights.Count == 0)
            throw new ArgumentException("至少需要一位分攤成員", nameof(weights));
        if (weights.Any(w => w <= 0))
            throw new ArgumentOutOfRangeException(nameof(weights), "比例必須大於 0");
        if (total <= 0)
            throw new ArgumentOutOfRangeException(nameof(total), "金額必須大於 0");
        if (decimals < 0)
            throw new ArgumentOutOfRangeException(nameof(decimals), "小數位數不能是負數");

        var factor = Pow10(decimals);
        var totalUnits = total * factor;
        if (totalUnits != decimal.Truncate(totalUnits))
            throw new ArgumentException($"金額最多只能有 {decimals} 位小數", nameof(total));

        var units = (long)totalUnits;
        var weightSum = weights.Sum();
        var count = weights.Count;

        var baseUnits = new long[count];
        var fractions = new decimal[count];

        for (var i = 0; i < count; i++)
        {
            var exact = units * weights[i] / weightSum;
            baseUnits[i] = (long)decimal.Floor(exact);
            fractions[i] = exact - baseUnits[i];
        }

        var remainder = units - baseUnits.Sum();

        var receivers = Enumerable.Range(0, count)
            .OrderByDescending(i => fractions[i])
            .ThenBy(i => i)
            .Take((int)remainder);

        foreach (var i in receivers)
            baseUnits[i]++;

        return baseUnits.Select(u => u / factor).ToList();
    }

    private static decimal Pow10(int decimals)
    {
        decimal result = 1;
        for (var i = 0; i < decimals; i++) result *= 10;
        return result;
    }
}