using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MonitorWeb.Application.DTOs;
using MonitorWeb.Application.Interfaces;
using MonitorWeb.Domain.Entities;

namespace MonitorWeb.Application.Services;

public class DashboardService
{
    private readonly IServerRepository _serverRepo;
    private readonly IMetricRepository _metricRepo;
    private readonly IAlertRepository _alertRepo;

    public DashboardService(IServerRepository serverRepo, IMetricRepository metricRepo, IAlertRepository alertRepo)
    {
        _serverRepo = serverRepo;
        _metricRepo = metricRepo;
        _alertRepo = alertRepo;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var servers = (await _serverRepo.GetAllAsync()).ToList();
        var serverDtos = new List<ServerDto>();
        var cpuList = new List<double>();
        var ramList = new List<double>();
        var diskList = new List<double>();

        foreach (var s in servers)
        {
            var lastMetric = await _metricRepo.GetLastByServerIdAsync(s.Id);
            serverDtos.Add(new ServerDto(
                s.Id, s.Hostname, s.Nickname, s.IpAddress, s.OperatingSystem,
                s.Status, s.LastSeen, s.CreatedAt,
                lastMetric == null ? null : new MetricDto(
                    lastMetric.Id, lastMetric.ServerId,
                    lastMetric.CpuUsage, lastMetric.RamUsage, lastMetric.RamTotal,
                    lastMetric.DiskUsage, lastMetric.DiskTotal,
                    lastMetric.NetworkIn, lastMetric.NetworkOut,
                    lastMetric.Uptime, lastMetric.CollectedAt)
            ));

            if (lastMetric != null)
            {
                cpuList.Add(lastMetric.CpuUsage);
                double ramPct = lastMetric.RamTotal > 0 ? (lastMetric.RamUsage / lastMetric.RamTotal) * 100 : 0;
                ramList.Add(ramPct);
                double diskPct = lastMetric.DiskTotal > 0 ? (lastMetric.DiskUsage / lastMetric.DiskTotal) * 100 : 0;
                diskList.Add(diskPct);
            }
        }

        var alerts = await _alertRepo.GetAllAsync(activeOnly: true);
        int totalServers = servers.Count;
        int onlineServers = servers.Count(s => s.Status == ServerStatus.Online);
        int offlineServers = servers.Count(s => s.Status == ServerStatus.Offline);

        return new DashboardDto(
            totalServers, onlineServers, offlineServers,
            cpuList.Count > 0 ? cpuList.Average() : 0,
            ramList.Count > 0 ? ramList.Average() : 0,
            diskList.Count > 0 ? diskList.Average() : 0,
            alerts.Count(),
            serverDtos
        );
    }
}
