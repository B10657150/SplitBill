using SplitBill.Api.Services;

namespace SplitBill.Tests;

public class SettlementCalculatorTests
{
    private static MemberBalance B(int id, decimal net) =>
        new(id, $"成員{id}", 0m, 0m, net);

    /// <summary>把轉帳套用到餘額上，檢查是否每個人都結清</summary>
    private static void AssertAllSettled(IEnumerable<MemberBalance> balances, IEnumerable<Transfer> transfers)
    {
        var remaining = balances.ToDictionary(b => b.MemberId, b => b.Net);

        foreach (var t in transfers)
        {
            remaining[t.FromMemberId] += t.Amount;   // 欠錢的人付出去，負數往 0 靠近
            remaining[t.ToMemberId] -= t.Amount;     // 拿錢的人收到，正數往 0 靠近
        }

        Assert.All(remaining.Values, v => Assert.Equal(0m, v));
    }

    [Fact]
    public void Calculate_Three_People_Example()
    {
        var balances = new[] { B(1, 500m), B(2, -100m), B(3, -400m) };

        var transfers = SettlementCalculator.Calculate(balances);

        Assert.Equal(2, transfers.Count);
        Assert.Equal((3, 1, 400m), (transfers[0].FromMemberId, transfers[0].ToMemberId, transfers[0].Amount));
        Assert.Equal((2, 1, 100m), (transfers[1].FromMemberId, transfers[1].ToMemberId, transfers[1].Amount));
    }

    [Fact]
    public void Calculate_Two_People_One_Transfer()
    {
        var balances = new[] { B(1, 748m), B(2, -748m) };

        var transfers = SettlementCalculator.Calculate(balances);

        var transfer = Assert.Single(transfers);
        Assert.Equal(2, transfer.FromMemberId);
        Assert.Equal(1, transfer.ToMemberId);
        Assert.Equal(748m, transfer.Amount);
    }

    [Fact]
    public void Calculate_Everyone_Zero_No_Transfers()
    {
        var balances = new[] { B(1, 0m), B(2, 0m), B(3, 0m) };

        Assert.Empty(SettlementCalculator.Calculate(balances));
    }

    [Fact]
    public void Calculate_Ignores_Members_With_Zero_Balance()
    {
        var balances = new[] { B(1, 300m), B(2, 0m), B(3, -300m), B(4, 0m) };

        var transfers = SettlementCalculator.Calculate(balances);

        var transfer = Assert.Single(transfers);
        Assert.Equal((3, 1), (transfer.FromMemberId, transfer.ToMemberId));
    }

    [Fact]
    public void Calculate_Complex_Case_Settles_Everyone_Within_N_Minus_1()
    {
        var balances = new[]
        {
            B(1, 1200m), B(2, 350m), B(3, -800m), B(4, -500m), B(5, -250m)
        };

        var transfers = SettlementCalculator.Calculate(balances);

        Assert.True(transfers.Count <= balances.Length - 1);
        Assert.All(transfers, t => Assert.True(t.Amount > 0));
        AssertAllSettled(balances, transfers);
    }

    [Fact]
    public void Calculate_Throws_When_Sum_Is_Not_Zero()
    {
        var balances = new[] { B(1, 100m), B(2, -50m) };

        Assert.Throws<ArgumentException>(() => SettlementCalculator.Calculate(balances));
    }
}