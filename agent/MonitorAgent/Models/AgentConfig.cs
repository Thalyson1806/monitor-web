namespace MonitorAgent.Models;

public class AgentConfig
{
    public string ApiBaseUrl { get; set; } = "http://localhost:5000";
    public int CollectIntervalSeconds { get; set; } = 30;
    public string? ServerId { get; set; }
    public string? ApiKey { get; set; }
}
