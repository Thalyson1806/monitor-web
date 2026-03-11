using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MonitorWeb.Application.DTOs;
using MonitorWeb.Application.Interfaces;

namespace MonitorWeb.Application.Services;

public class AlertService
{
    private readonly IAlertRepository _alertRepo;
    private readonly IServerRepository _serverRepo;

    public AlertService(IAlertRepository alertRepo, IServerRepository serverRepo)
    {
        _alertRepo = alertRepo;
        _serverRepo = serverRepo;
    }

    public async Task<IEnumerable<AlertDto>> GetAllAsync(bool activeOnly = false)
    {
        var alerts = await _alertRepo.GetAllAsync(activeOnly);
        var result = new List<AlertDto>();
        foreach (var a in alerts)
        {
            var server = await _serverRepo.GetByIdAsync(a.ServerId);
            result.Add(new AlertDto(a.Id, a.ServerId, server?.Nickname ?? a.ServerId.ToString(),
                a.Type, a.Status, a.Message, a.Value, a.CreatedAt, a.ResolvedAt));
        }
        return result;
    }

    public async Task<IEnumerable<AlertDto>> GetByServerIdAsync(Guid serverId)
    {
        var alerts = await _alertRepo.GetByServerIdAsync(serverId);
        var server = await _serverRepo.GetByIdAsync(serverId);
        return alerts.Select(a => new AlertDto(a.Id, a.ServerId, server?.Nickname ?? "",
            a.Type, a.Status, a.Message, a.Value, a.CreatedAt, a.ResolvedAt));
    }
}
