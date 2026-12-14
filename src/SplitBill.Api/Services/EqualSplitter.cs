namespace SplitBill.Api.Services;

public static class EqualSplitter
{
    /// <summary>
    /// 把總金額平均分給 count 個人，零頭從第一個人開始分配，保證加總等於總金額。
    /// </summary>
    public static IReadOnlyList<decimal> Split(decimal total, int count, int decimals = 0)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), "分攤人數必須大於 0");
        if (total <= 0)
            throw new ArgumentOutOfRangeException(nameof(total), "金額必須大於 0");
        if (decimals < 0)
            throw new ArgumentOutOfRangeException(nameof(decimals), "小數位數不能是負數");

        var factor = Pow10(decimals);                    // 小數 0 位 → 1；2 位 → 100
        var totalUnits = total * factor;                 // 換算成「最小單位」，例如 100.50 元 → 10050 分

        if (totalUnits != decimal.Truncate(totalUnits))
            throw new ArgumentException($"金額最多只能有 {decimals} 位小數", nameof(total));

        var units = (long)totalUnits;
        var baseUnits = units / count;                   // 每人基本分到的單位數
        var remainder = units % count;                   // 分不完的零頭

        var shares = new decimal[count];
        for (var i = 0; i < count; i++)
        {
            var share = baseUnits + (i < remainder ? 1 : 0);
            shares[i] = share / factor;
        }

        return shares;
    }

    private static decimal Pow10(int decimals)
    {
        decimal result = 1;
        for (var i = 0; i < decimals; i++) result *= 10;
        return result;
    }
}