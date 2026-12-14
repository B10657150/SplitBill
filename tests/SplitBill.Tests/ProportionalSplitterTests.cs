using SplitBill.Api.Services;

namespace SplitBill.Tests;

public class ProportionalSplitterTests
{
    [Fact]
    public void Split_By_Ratio_2_1_1()
    {
        var shares = ProportionalSplitter.Split(100m, new[] { 2m, 1m, 1m });

        Assert.Equal(new[] { 50m, 25m, 25m }, shares);
    }

    [Fact]
    public void Split_Gives_Remainder_To_Largest_Fraction()
    {
        // 2246 × 2/3 = 1497.33，2246 × 1/3 = 748.67 → 零頭給小數較大的第二人
        var shares = ProportionalSplitter.Split(2246m, new[] { 60000m, 30000m });

        Assert.Equal(new[] { 1497m, 749m }, shares);
    }

    [Fact]
    public void Split_Equal_Weights_Gives_Remainder_To_First()
    {
        var shares = ProportionalSplitter.Split(100m, new[] { 1m, 1m, 1m });

        Assert.Equal(new[] { 34m, 33m, 33m }, shares);
    }

    [Fact]
    public void Split_With_Exact_Twd_Amounts_Keeps_Them()
    {
        // 台幣自訂金額：匯率 1，結果應該和輸入完全一樣
        var shares = ProportionalSplitter.Split(1000m, new[] { 450m, 300m, 250m });

        Assert.Equal(new[] { 450m, 300m, 250m }, shares);
    }

    [Theory]
    [InlineData(2246, new[] { 60000.0, 30000.0 })]
    [InlineData(1001, new[] { 1.0, 1.0, 1.0, 1.0 })]
    [InlineData(777, new[] { 3.5, 2.25, 1.0, 0.5 })]
    [InlineData(1, new[] { 1.0, 1.0, 1.0 })]
    public void Split_Sum_Always_Equals_Total(decimal total, double[] weights)
    {
        var shares = ProportionalSplitter.Split(total, weights.Select(w => (decimal)w).ToList());

        Assert.Equal(weights.Length, shares.Count);
        Assert.Equal(total, shares.Sum());
    }

    [Fact]
    public void Split_Throws_When_No_Weights()
    {
        Assert.Throws<ArgumentException>(() => ProportionalSplitter.Split(100m, Array.Empty<decimal>()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Split_Throws_When_Weight_Is_Not_Positive(decimal badWeight)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ProportionalSplitter.Split(100m, new[] { 1m, badWeight }));
    }
}