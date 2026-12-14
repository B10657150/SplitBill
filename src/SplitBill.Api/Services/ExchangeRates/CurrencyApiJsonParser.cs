using System.Text.Json;

namespace SplitBill.Api.Services.ExchangeRates;

public static class CurrencyApiJsonParser
{
    /// <summary>
    /// 解析 {"date":"2026-12-11","krw":{"twd":0.0249,...}}，回傳 1 單位外幣 = 多少台幣
    /// </summary>
    public static decimal? ParseTwdRate(string json, string currency)
    {
        var code = currency.Trim().ToLowerInvariant();

        try
        {
            using var doc = JsonDocument.Parse(json);

            if (doc.RootElement.TryGetProperty(code, out var rates) &&
                rates.TryGetProperty("twd", out var twd) &&
                twd.TryGetDecimal(out var rate) &&
                rate > 0)
            {
                return rate;
            }
        }
        catch (JsonException)
        {
            // 回應不是 JSON（例如錯誤頁面）
        }

        return null;
    }
}