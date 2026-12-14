using Microsoft.AspNetCore.Mvc;
using SplitBill.Shared.Dtos;
using SplitBill.Api.Services;

namespace SplitBill.Api.Controllers;

[ApiController]
[Route("api/groups/{groupId:int}/settlements")]
public class SettlementsController : ApiControllerBase
{
    private readonly IBalanceService _service;

    public SettlementsController(IBalanceService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<SettlementResponse>> Get(int groupId)
    {
        var result = await _service.GetSettlementsAsync(groupId);
        return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error, result.Message);
    }
}