using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Models;
using TaskManager.Application.Services;

namespace TaskManager.Api.Controllers;

[ApiController, Authorize, Route("api/tasks")]
public sealed class TasksController(TaskService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await service.GetAllAsync(UserId, ct));
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await service.GetByIdAsync(id, UserId, ct);
        return result.Success ? Ok(result.Value) : NotFound(new { message = result.Error });
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskRequest request, CancellationToken ct)
    {
        var result = await service.CreateAsync(request, UserId, ct);
        return result.Success ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value) : BadRequest(new { message = result.Error });
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateTaskRequest request, CancellationToken ct)
    {
        var result = await service.UpdateAsync(id, request, UserId, ct);
        return result.Success ? Ok(result.Value) : result.ErrorType == TaskManager.Application.Common.ServiceErrorType.NotFound ? NotFound(new { message = result.Error }) : BadRequest(new { message = result.Error });
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await service.DeleteAsync(id, UserId, ct);
        return result.Success ? NoContent() : NotFound(new { message = result.Error });
    }
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
