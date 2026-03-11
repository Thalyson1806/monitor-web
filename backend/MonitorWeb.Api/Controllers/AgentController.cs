using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MonitorWeb.Application.DTOs;
using MonitorWeb.Application.Services;

namespace MonitorWeb.Api.Controllers;

[ApiController]
[Route("api/agent")]
public class AgentController : ControllerBase
{
    private readonly ServerService _serverService;
    public AgentController(ServerService serverService) => _serverService = serverService;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] AgentRegisterDto dto)
        => Ok(await _serverService.RegisterAgentAsync(dto));
}
