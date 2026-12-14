namespace SplitBill.Api.Services.ExchangeRates;

public static class CurrencyConverter
{
    /// <summary>外幣換算成台幣，四捨五入到整數（0.5 進位）</summary>
    public static decimal ToTwd(decimal originalAmount, decimal rate) =>
        Math.Round(originalAmount * rate, 0, MidpointRounding.AwayFromZero);
}