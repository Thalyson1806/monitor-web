using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitorWeb.Application.Services;

namespace MonitorWeb.Api.Controllers;

[ApiController]
[Route("api/alerts")]
[Authorize]
public class AlertsController : ControllerBase
{
    private readonly AlertService _alertService;
    public AlertsController(AlertService alertService) => _alertService = alertService;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = false)
        => Ok(await _alertService.GetAllAsync(activeOnly));

    [HttpGet("server/{serverId:guid}")]
    public async Task<IActionResult> GetByServer(Guid serverId)
        => Ok(await _alertService.GetByServerIdAsync(serverId));
}
