namespace MonitorWeb.Domain.Entities;

public enum AlertType
{
    CpuHigh = 0,
    RamHigh = 1,
    DiskHigh = 2,
    ServerOffline = 3
}

public enum AlertStatus
{
    Active = 0,
    Resolved = 1
}
