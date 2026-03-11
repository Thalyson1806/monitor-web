using System.Text.Json.Serialization;

namespace MonitorAgent.Models;

public record AgentRegisterRequest(
    [property: JsonPropertyName("hostname")] string Hostname,
    [property: JsonPropertyName("ipAddress")] string IpAddress,
    [property: JsonPropertyName("operatingSystem")] string OperatingSystem
);

public record AgentRegisterResponse(
    [property: JsonPropertyName("serverId")] Guid ServerId,
    [property: JsonPropertyName("apiKey")] string ApiKey
);

public record MetricPayload(
    [property: JsonPropertyName("cpuUsage")] double CpuUsage,
    [property: JsonPropertyName("ramUsage")] double RamUsage,
    [property: JsonPropertyName("ramTotal")] double RamTotal,
    [property: JsonPropertyName("diskUsage")] double DiskUsage,
    [property: JsonPropertyName("diskTotal")] double DiskTotal,
    [property: JsonPropertyName("networkIn")] double NetworkIn,
    [property: JsonPropertyName("networkOut")] double NetworkOut,
    [property: JsonPropertyName("uptime")] long Uptime
);

public record SystemMetrics(
    double CpuUsage,
    double RamUsageBytes,
    double RamTotalBytes,
    double DiskUsageBytes,
    double DiskTotalBytes,
    double NetworkInBytes,
    double NetworkOutBytes,
    long UptimeSeconds
);
