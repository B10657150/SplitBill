using SplitBill.Api.Entities;
using SplitBill.Api.Services;

namespace SplitBill.Tests;

public class BalanceCalculatorTests
{
    private static readonly List<Member> Members = new()
    {
        new Member { Id = 1, Name = "張素濡" },
        new Member { Id = 2, Name = "巴凱楨" },
        new Member { Id = 3, Name = "小華" }
    };

    [Fact]
    public void Calculate_Example_From_Description()
    {
        // 晚餐 900（張素濡付）、計程車 300（巴凱楨付），都是三人平均
        var paid = new Dictionary<int, decimal> { [1] = 900m, [2] = 300m };
        var owed = new Dictionary<int, decimal> { [1] = 400m, [2] = 400m, [3] = 400m };

        var balances = BalanceCalculator.Calculate(Members, paid, owed);

        Assert.Equal(500m, balances.Single(b => b.MemberId == 1).Net);
        Assert.Equal(-100m, balances.Single(b => b.MemberId == 2).Net);
        Assert.Equal(-400m, balances.Single(b => b.MemberId == 3).Net);
    }

    [Fact]
    public void Calculate_Net_Sum_Is_Zero()
    {
        var paid = new Dictionary<int, decimal> { [1] = 1356m, [2] = 2246m, [3] = 87m };
        var owed = new Dictionary<int, decimal> { [1] = 1263m, [2] = 1213m, [3] = 1213m };

        var balances = BalanceCalculator.Calculate(Members, paid, owed);

        Assert.Equal(0m, balances.Sum(b => b.Net));
    }

    [Fact]
    public void Calculate_Member_Without_Expenses_Has_Zero()
    {
        var paid = new Dictionary<int, decimal> { [1] = 100m };
        var owed = new Dictionary<int, decimal> { [1] = 50m, [2] = 50m };

        var balances = BalanceCalculator.Calculate(Members, paid, owed);

        var xiaoHua = balances.Single(b => b.MemberId == 3);
        Assert.Equal(0m, xiaoHua.Paid);
        Assert.Equal(0m, xiaoHua.Owed);
        Assert.Equal(0m, xiaoHua.Net);
    }

    [Fact]
    public void Calculate_Orders_By_Net_Descending()
    {
        var paid = new Dictionary<int, decimal> { [3] = 600m };
        var owed = new Dictionary<int, decimal> { [1] = 200m, [2] = 200m, [3] = 200m };

        var balances = BalanceCalculator.Calculate(Members, paid, owed);

        Assert.Equal(new[] { 3, 1, 2 }, balances.Select(b => b.MemberId));
    }

    [Fact]
    public void Calculate_No_Expenses_Everyone_Is_Zero()
    {
        var balances = BalanceCalculator.Calculate(
            Members,
            new Dictionary<int, decimal>(),
            new Dictionary<int, decimal>());

        Assert.All(balances, b => Assert.Equal(0m, b.Net));
        Assert.Equal(3, balances.Count);
    }
}