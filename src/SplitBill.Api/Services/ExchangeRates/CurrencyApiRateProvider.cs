using Microsoft.Extensions.Caching.Memory;

namespace SplitBill.Api.Services.ExchangeRates;

public class CurrencyApiRateProvider : IExchangeRateProvider
{
    private const int MaxLookbackDays = 7;

    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CurrencyApiRateProvider> _logger;

    public CurrencyApiRateProvider(
        HttpClient http,
        IMemoryCache cache,
        ILogger<CurrencyApiRateProvider> logger)
    {
        _http = http;
        _cache = cache;
        _logger = logger;
    }

    public async Task<ExchangeRateQuote?> GetRateAsync(string currency, DateOnly date, CancellationToken ct = default)
    {
        currency = currency.Trim().ToUpperInvariant();

        if (currency == "TWD")
            return new ExchangeRateQuote("TWD", 1m, date);

        if (currency.Length != 3 || !currency.All(char.IsAsciiLetter))
            return null;

        // 指定日期還沒有資料（例如今天稍早或未來日期），就往前找
        for (var i = 0; i < MaxLookbackDays; i++)
        {
            var day = date.AddDays(-i);
            var rate = await GetRateForDayAsync(currency, day, ct);
            if (rate is not null)
                return new ExchangeRateQuote(currency, rate.Value, day);
        }

        _logger.LogWarning("找不到 {Currency} 在 {Date} 前 {Days} 天內的匯率", currency, date, MaxLookbackDays);
        return null;
    }

    private async Task<decimal?> GetRateForDayAsync(string currency, DateOnly day, CancellationToken ct)
    {
        var cacheKey = $"currency-api:{currency}:{day:yyyy-MM-dd}";
        if (_cache.TryGetValue(cacheKey, out decimal cached))
            return cached;

        var url = $"npm/@fawazahmed0/currency-api@{day:yyyy-MM-dd}/v1/currencies/{currency.ToLowerInvariant()}.json";

        try
        {
            using var response = await _http.GetAsync(url, ct);
            if (!response.IsSuccessStatusCode)
                return null;   // 404：那一天沒有資料，或幣別不存在

            var json = await response.Content.ReadAsStringAsync(ct);
            var rate = CurrencyApiJsonParser.ParseTwdRate(json, currency);

            if (rate is not null)
                _cache.Set(cacheKey, rate.Value, TimeSpan.FromHours(12));

            return rate;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogWarning(ex, "無法取得 {Currency} 在 {Date} 的匯率", currency, day);
            return null;
        }
    }
}