using System;

namespace MonitorWeb.Domain.Entities;

public class Metric
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ServerId { get; set; }
    public Server Server { get; set; } = null!;
    public double CpuUsage { get; set; }
    public double RamUsage { get; set; }
    public double RamTotal { get; set; }
    public double DiskUsage { get; set; }
    public double DiskTotal { get; set; }
    public double NetworkIn { get; set; }
    public double NetworkOut { get; set; }
    public long Uptime { get; set; }
    public DateTime CollectedAt { get; set; } = DateTime.UtcNow;
}
