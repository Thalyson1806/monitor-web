using System;

namespace MonitorWeb.Application.DTOs;

public record MetricDto(
    Guid Id,
    Guid ServerId,
    double CpuUsage,
    double RamUsage,
    double RamTotal,
    double DiskUsage,
    double DiskTotal,
    double NetworkIn,
    double NetworkOut,
    long Uptime,
    DateTime CollectedAt
);

public record CreateMetricDto(
    double CpuUsage,
    double RamUsage,
    double RamTotal,
    double DiskUsage,
    double DiskTotal,
    double NetworkIn,
    double NetworkOut,
    long Uptime
);
