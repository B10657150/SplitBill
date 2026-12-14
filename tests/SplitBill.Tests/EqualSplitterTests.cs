using SplitBill.Api.Services;

namespace SplitBill.Tests;

public class EqualSplitterTests
{
    [Fact]
    public void Split_100_To_3_People_Gives_Remainder_To_First()
    {
        var shares = EqualSplitter.Split(100m, 3);

        Assert.Equal(new[] { 34m, 33m, 33m }, shares);
    }

    [Fact]
    public void Split_Evenly_Divisible_Amount_Gives_Equal_Shares()
    {
        var shares = EqualSplitter.Split(90m, 3);

        Assert.Equal(new[] { 30m, 30m, 30m }, shares);
    }

    [Fact]
    public void Split_To_One_Person_Gives_Full_Amount()
    {
        var shares = EqualSplitter.Split(100m, 1);

        Assert.Equal(new[] { 100m }, shares);
    }

    [Fact]
    public void Split_With_Two_Decimals_Distributes_Cents()
    {
        var shares = EqualSplitter.Split(100m, 3, decimals: 2);

        Assert.Equal(new[] { 33.34m, 33.33m, 33.33m }, shares);
    }

    [Fact]
    public void Split_Amount_Smaller_Than_People_Gives_Some_Zero()
    {
        var shares = EqualSplitter.Split(2m, 3);

        Assert.Equal(new[] { 1m, 1m, 0m }, shares);
    }

    [Theory]
    [InlineData(100, 3, 0)]
    [InlineData(1000, 7, 0)]
    [InlineData(99.99, 4, 2)]
    [InlineData(1, 6, 2)]
    [InlineData(12345, 11, 0)]
    public void Split_Sum_Always_Equals_Total(decimal total, int count, int decimals)
    {
        var shares = EqualSplitter.Split(total, count, decimals);

        Assert.Equal(count, shares.Count);
        Assert.Equal(total, shares.Sum());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Split_Throws_When_Count_Is_Not_Positive(int count)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EqualSplitter.Split(100m, count));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void Split_Throws_When_Total_Is_Not_Positive(decimal total)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EqualSplitter.Split(total, 3));
    }

    [Fact]
    public void Split_Throws_When_Total_Has_Too_Many_Decimals()
    {
        Assert.Throws<ArgumentException>(() => EqualSplitter.Split(100.5m, 3, decimals: 0));
    }
}