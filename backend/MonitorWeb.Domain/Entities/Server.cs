using System;
using System.Collections.Generic;

namespace MonitorWeb.Domain.Entities;

public class Server
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Hostname { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string OperatingSystem { get; set; } = string.Empty;
    public ServerStatus Status { get; set; } = ServerStatus.Unknown;
    public DateTime LastSeen { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string ApiKey { get; set; } = string.Empty;
    public ICollection<Metric> Metrics { get; set; } = new List<Metric>();
    public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
}
