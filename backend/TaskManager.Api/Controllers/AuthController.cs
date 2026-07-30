using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Common;
using TaskManager.Application.Models;
using TaskManager.Application.Services;

namespace TaskManager.Api.Controllers;

[ApiController, Route("api/auth")]
public sealed class AuthController(AuthService service) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        var result = await service.RegisterAsync(request, ct);
        return result.Success ? Ok(result.Value) : result.ErrorType == ServiceErrorType.Conflict ? Conflict(new { message = result.Error }) : BadRequest(new { message = result.Error });
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await service.LoginAsync(request, ct);
        return result.Success ? Ok(result.Value) : Unauthorized(new { message = result.Error });
    }
    [AllowAnonymous, HttpGet("public")]
    public IActionResult Public() => Ok(new { message = "This endpoint is public." });
    [Authorize, HttpGet("protected")]
    public IActionResult Protected() => Ok(new { message = $"Hello {User.Identity?.Name}. This endpoint is protected." });
}
