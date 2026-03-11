using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitorWeb.Application.DTOs;
using MonitorWeb.Application.Services;

namespace MonitorWeb.Api.Controllers;

[ApiController]
[Route("api/servers")]
[Authorize]
public class ServersController : ControllerBase
{
    private readonly ServerService _serverService;
    public ServersController(ServerService serverService) => _serverService = serverService;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _serverService.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var server = await _serverService.GetByIdAsync(id);
        return server == null ? NotFound() : Ok(server);
    }

    [HttpPut("{id:guid}/nickname")]
    public async Task<IActionResult> UpdateNickname(Guid id, [FromBody] UpdateServerDto dto)
    {
        var server = await _serverService.UpdateNicknameAsync(id, dto);
        return server == null ? NotFound() : Ok(server);
    }
}
