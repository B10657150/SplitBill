using SplitBill.Api.Services.ExchangeRates;

namespace SplitBill.Tests;

public class CurrencyApiJsonParserTests
{
    private const string SampleJson = """
        {
          "date": "2026-12-11",
          "krw": { "twd": 0.024952343, "usd": 0.00072, "jpy": 0.11 }
        }
        """;

    [Fact]
    public void Parse_Returns_Twd_Rate()
    {
        Assert.Equal(0.024952343m, CurrencyApiJsonParser.ParseTwdRate(SampleJson, "KRW"));
    }

    [Fact]
    public void Parse_Is_Case_Insensitive()
    {
        Assert.Equal(0.024952343m, CurrencyApiJsonParser.ParseTwdRate(SampleJson, "krw"));
    }

    [Fact]
    public void Parse_Returns_Null_When_Currency_Does_Not_Match()
    {
        Assert.Null(CurrencyApiJsonParser.ParseTwdRate(SampleJson, "USD"));
    }

    [Fact]
    public void Parse_Returns_Null_When_Twd_Is_Missing()
    {
        const string json = """{ "date": "2026-12-11", "krw": { "usd": 0.00072 } }""";
        Assert.Null(CurrencyApiJsonParser.ParseTwdRate(json, "KRW"));
    }

    [Fact]
    public void Parse_Returns_Null_For_Html_Page()
    {
        const string html = "<!DOCTYPE html><html><title>Challenge Validation</title></html>";
        Assert.Null(CurrencyApiJsonParser.ParseTwdRate(html, "KRW"));
    }
}

public class CurrencyConverterTests
{
    [Theory]
    [InlineData(50000, 0.02712, 1356)]     // 剛好整數
    [InlineData(10000, 0.02661, 266)]      // 266.1 → 266
    [InlineData(12345, 0.02712, 335)]      // 334.7964 → 335
    [InlineData(100, 0.025, 3)]            // 2.5 → 3（0.5 進位）
    [InlineData(300, 1, 300)]              // 台幣匯率 1
    public void ToTwd_Rounds_To_Whole_Dollar(decimal original, decimal rate, decimal expected)
    {
        Assert.Equal(expected, CurrencyConverter.ToTwd(original, rate));
    }
}