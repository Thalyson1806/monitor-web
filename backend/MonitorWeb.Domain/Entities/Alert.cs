using System;

namespace MonitorWeb.Domain.Entities;

public class Alert
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ServerId { get; set; }
    public Server Server { get; set; } = null!;
    public AlertType Type { get; set; }
    public AlertStatus Status { get; set; } = AlertStatus.Active;
    public string Message { get; set; } = string.Empty;
    public double Value { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }
}
