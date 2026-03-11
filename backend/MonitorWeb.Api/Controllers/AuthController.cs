using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MonitorWeb.Application.DTOs;
using MonitorWeb.Application.Services;

namespace MonitorWeb.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    public AuthController(AuthService authService) => _authService = authService;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (result == null) return Unauthorized(new { message = "Invalid credentials" });
        return Ok(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        if (result == null) return Conflict(new { message = "Username already exists" });
        return Ok(result);
    }

    [HttpPost("init-admin")]
    public async Task<IActionResult> InitAdmin([FromBody] LoginDto dto)
    {
        var result = await _authService.InitAdminAsync(dto.Username, dto.Password);
        if (result == null) return Conflict(new { message = "Admin already initialized" });
        return Ok(result);
    }
}
