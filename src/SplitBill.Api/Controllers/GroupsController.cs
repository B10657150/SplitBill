using Microsoft.AspNetCore.Mvc;
using SplitBill.Shared.Dtos;
using SplitBill.Api.Services;

namespace SplitBill.Api.Controllers;

[ApiController]
[Route("api/groups")]
public class GroupsController : ControllerBase
{
    private readonly IGroupService _service;

    public GroupsController(IGroupService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<GroupResponse>>> GetAll() =>
        Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GroupResponse>> GetById(int id)
    {
        var group = await _service.GetByIdAsync(id);
        return group is null ? NotFound() : Ok(group);
    }

    [HttpPost]
    public async Task<ActionResult<GroupResponse>> Create(CreateGroupRequest request)
    {
        var group = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = group.Id }, group);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<GroupResponse>> Update(int id, UpdateGroupRequest request)
    {
        var group = await _service.UpdateAsync(id, request);
        return group is null ? NotFound() : Ok(group);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await _service.DeleteAsync(id) ? NoContent() : NotFound();
}