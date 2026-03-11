using System.Collections.Generic;

namespace MonitorWeb.Application.DTOs;

public record DashboardDto(
    int TotalServers,
    int OnlineServers,
    int OfflineServers,
    double AvgCpuUsage,
    double AvgRamUsage,
    double AvgDiskUsage,
    int ActiveAlerts,
    IEnumerable<ServerDto> Servers
);
