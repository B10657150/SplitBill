using Microsoft.AspNetCore.Mvc;
using SplitBill.Api.Dtos;
using SplitBill.Api.Services;

namespace SplitBill.Api.Controllers;

[ApiController]
[Route("api/groups/{groupId:int}/members")]
public class MembersController : ControllerBase
{
    private readonly IMemberService _service;

    public MembersController(IMemberService service)
    {
        _service = service;
    }

    [HttpGet("{memberId:int}")]
    public async Task<ActionResult<MemberResponse>> GetById(int groupId, int memberId)
    {
        var result = await _service.GetAsync(groupId, memberId);
        return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error, result.Message);
    }

    [HttpPost]
    public async Task<ActionResult<MemberResponse>> Create(int groupId, CreateMemberRequest request)
    {
        var result = await _service.CreateAsync(groupId, request);
        if (!result.IsSuccess)
            return ToProblem(result.Error, result.Message);

        return CreatedAtAction(
            nameof(GetById),
            new { groupId, memberId = result.Value!.Id },
            result.Value);
    }

    [HttpDelete("{memberId:int}")]
    public async Task<IActionResult> Delete(int groupId, int memberId)
    {
        var result = await _service.DeleteAsync(groupId, memberId);
        return result.IsSuccess ? NoContent() : ToProblem(result.Error, result.Message);
    }

    [HttpPut("{memberId:int}")]
    public async Task<ActionResult<MemberResponse>> Update(int groupId, int memberId, UpdateMemberRequest request)
    {
        var result = await _service.UpdateAsync(groupId, memberId, request);
        return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error, result.Message);
    }

    private ObjectResult ToProblem(ErrorType? error, string? message) =>
        Problem(
            detail: message,
            statusCode: error == ErrorType.NotFound
                ? StatusCodes.Status404NotFound
                : StatusCodes.Status409Conflict);
}