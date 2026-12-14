using Microsoft.AspNetCore.Mvc;
using SplitBill.Shared.Dtos;
using SplitBill.Api.Services;

namespace SplitBill.Api.Controllers;

[ApiController]
[Route("api/groups/{groupId:int}/expenses")]
public class ExpensesController : ApiControllerBase
{
    private readonly IExpenseService _service;

    public ExpensesController(IExpenseService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<ExpenseResponse>>> GetAll(int groupId)
    {
        var result = await _service.GetByGroupAsync(groupId);
        return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error, result.Message);
    }

    [HttpGet("{expenseId:int}")]
    public async Task<ActionResult<ExpenseResponse>> GetById(int groupId, int expenseId)
    {
        var result = await _service.GetAsync(groupId, expenseId);
        return result.IsSuccess ? Ok(result.Value) : ToProblem(result.Error, result.Message);
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseResponse>> Create(
        int groupId, CreateExpenseRequest request, CancellationToken ct)
    {
        var result = await _service.CreateAsync(groupId, request, ct);
        if (!result.IsSuccess)
            return ToProblem(result.Error, result.Message);

        return CreatedAtAction(
            nameof(GetById),
            new { groupId, expenseId = result.Value!.Id },
            result.Value);
    }

    [HttpDelete("{expenseId:int}")]
    public async Task<IActionResult> Delete(int groupId, int expenseId)
    {
        var result = await _service.DeleteAsync(groupId, expenseId);
        return result.IsSuccess ? NoContent() : ToProblem(result.Error, result.Message);
    }
}