using Microsoft.AspNetCore.Mvc;
using SplitBill.Api.Services.ExchangeRates;

namespace SplitBill.Api.Controllers;

[ApiController]
[Route("api/exchange-rates")]
public class ExchangeRatesController : ControllerBase
{
    private readonly IExchangeRateProvider _provider;

    public ExchangeRatesController(IExchangeRateProvider provider)
    {
        _provider = provider;
    }

    [HttpGet("{currency}")]
    public async Task<ActionResult<ExchangeRateQuote>> Get(string currency, [FromQuery] DateOnly date, CancellationToken ct)
    {
        var quote = await _provider.GetRateAsync(currency, date, ct);
        return quote is null
            ? Problem(detail: $"找不到 {currency} 的匯率", statusCode: StatusCodes.Status404NotFound)
            : Ok(quote);
    }
}