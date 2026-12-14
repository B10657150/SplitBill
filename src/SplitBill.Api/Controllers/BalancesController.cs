using Microsoft.AspNetCore.Mvc;
using SplitBill.Shared.Dtos;
using SplitBill.Api.Services;

namespace SplitBill.Api.Controllers;

[ApiController]
[Route("api/groups/{groupId:int}/balances")]
public class BalancesController : ApiControllerBase
{
    private readonly IBalanceService _service;

    public BalancesController(IBalanceService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<GroupBalanceResponse>> Get(int groupId)
    {
        var result = await _service.GetBalancesAsync(groupId);
        return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error, result.Message);
    }
}