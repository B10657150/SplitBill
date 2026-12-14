namespace SplitBill.Api.Services.ExchangeRates;

/// <summary>1 單位外幣 = Rate 台幣，RateDate 是實際採用的報價日期</summary>
public record ExchangeRateQuote(string Currency, decimal Rate, DateOnly RateDate);

public interface IExchangeRateProvider
{
    /// <summary>取得指定日期的匯率；當天沒有報價就往前找，找不到回傳 null</summary>
    Task<ExchangeRateQuote?> GetRateAsync(string currency, DateOnly date, CancellationToken ct = default);
}