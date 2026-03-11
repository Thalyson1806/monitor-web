using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MonitorWeb.Application.DTOs;
using MonitorWeb.Application.Interfaces;
using MonitorWeb.Domain.Entities;

namespace MonitorWeb.Application.Services;

public class MetricService
{
    private readonly IMetricRepository _metricRepo;
    private readonly IServerRepository _serverRepo;
    private readonly IAlertRepository _alertRepo;
    private readonly INotificationService _notificationService;

    private const double CpuThreshold = 90.0;
    private const double RamThreshold = 90.0;
    private const double DiskThreshold = 90.0;

    public MetricService(
        IMetricRepository metricRepo,
        IServerRepository serverRepo,
        IAlertRepository alertRepo,
        INotificationService notificationService)
    {
        _metricRepo = metricRepo;
        _serverRepo = serverRepo;
        _alertRepo = alertRepo;
        _notificationService = notificationService;
    }

    public async Task<MetricDto> AddMetricAsync(Guid serverId, CreateMetricDto dto)
    {
        var metric = new Metric
        {
            ServerId = serverId,
            CpuUsage = dto.CpuUsage,
            RamUsage = dto.RamUsage,
            RamTotal = dto.RamTotal,
            DiskUsage = dto.DiskUsage,
            DiskTotal = dto.DiskTotal,
            NetworkIn = dto.NetworkIn,
            NetworkOut = dto.NetworkOut,
            Uptime = dto.Uptime,
            CollectedAt = DateTime.UtcNow
        };

        var created = await _metricRepo.AddAsync(metric);

        // Update server status
        var server = await _serverRepo.GetByIdAsync(serverId);
        if (server != null)
        {
            server.Status = ServerStatus.Online;
            server.LastSeen = DateTime.UtcNow;
            await _serverRepo.UpdateAsync(server);
        }

        var metricDto = MapToDto(created);
        await _notificationService.NotifyMetricUpdateAsync(metricDto);

        // Check alerts
        await CheckAlertsAsync(serverId, dto);

        return metricDto;
    }

    public async Task<IEnumerable<MetricDto>> GetByServerIdAsync(Guid serverId, int limit = 100)
    {
        var metrics = await _metricRepo.GetByServerIdAsync(serverId, limit);
        return metrics.Select(MapToDto);
    }

    private async Task CheckAlertsAsync(Guid serverId, CreateMetricDto dto)
    {
        var server = await _serverRepo.GetByIdAsync(serverId);
        if (server == null) return;

        await CheckThresholdAlert(serverId, AlertType.CpuHigh, dto.CpuUsage, CpuThreshold, $"CPU usage is {dto.CpuUsage:F1}% on {server.Nickname}");

        double ramPercent = dto.RamTotal > 0 ? (dto.RamUsage / dto.RamTotal) * 100 : 0;
        await CheckThresholdAlert(serverId, AlertType.RamHigh, ramPercent, RamThreshold, $"RAM usage is {ramPercent:F1}% on {server.Nickname}");

        double diskPercent = dto.DiskTotal > 0 ? (dto.DiskUsage / dto.DiskTotal) * 100 : 0;
        await CheckThresholdAlert(serverId, AlertType.DiskHigh, diskPercent, DiskThreshold, $"Disk usage is {diskPercent:F1}% on {server.Nickname}");
    }

    private async Task CheckThresholdAlert(Guid serverId, AlertType type, double value, double threshold, string message)
    {
        var existingAlert = await _alertRepo.GetActiveAlertAsync(serverId, type);
        if (value > threshold)
        {
            if (existingAlert == null)
            {
                var alert = new Alert
                {
                    ServerId = serverId,
                    Type = type,
                    Status = AlertStatus.Active,
                    Message = message,
                    Value = value
                };
                var created = await _alertRepo.AddAsync(alert);
                var server = await _serverRepo.GetByIdAsync(serverId);
                await _notificationService.NotifyAlertAsync(new AlertDto(
                    created.Id, created.ServerId, server?.Nickname ?? "",
                    created.Type, created.Status, created.Message, created.Value,
                    created.CreatedAt, created.ResolvedAt));
            }
        }
        else if (existingAlert != null)
        {
            existingAlert.Status = AlertStatus.Resolved;
            existingAlert.ResolvedAt = DateTime.UtcNow;
            await _alertRepo.UpdateAsync(existingAlert);
        }
    }

    private static MetricDto MapToDto(Metric m) => new(
        m.Id, m.ServerId, m.CpuUsage, m.RamUsage, m.RamTotal,
        m.DiskUsage, m.DiskTotal, m.NetworkIn, m.NetworkOut, m.Uptime, m.CollectedAt);
}
