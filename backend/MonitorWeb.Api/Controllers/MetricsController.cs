using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitorWeb.Application.DTOs;
using MonitorWeb.Application.Interfaces;
using MonitorWeb.Application.Services;

namespace MonitorWeb.Api.Controllers;

[ApiController]
[Route("api/metrics")]
public class MetricsController : ControllerBase
{
    private readonly MetricService _metricService;
    private readonly IServerRepository _serverRepo;

    public MetricsController(MetricService metricService, IServerRepository serverRepo)
    {
        _metricService = metricService;
        _serverRepo = serverRepo;
    }

    [HttpPost]
    public async Task<IActionResult> PostMetric([FromBody] CreateMetricDto dto)
    {
        var apiKey = Request.Headers["X-Api-Key"].ToString();
        if (string.IsNullOrEmpty(apiKey)) return Unauthorized();

        var server = await _serverRepo.GetByApiKeyAsync(apiKey);
        if (server == null) return Unauthorized();

        var metric = await _metricService.AddMetricAsync(server.Id, dto);
        return Ok(metric);
    }

    [Authorize]
    [HttpGet("{serverId:guid}")]
    public async Task<IActionResult> GetByServer(Guid serverId, [FromQuery] int limit = 100)
        => Ok(await _metricService.GetByServerIdAsync(serverId, limit));
}
