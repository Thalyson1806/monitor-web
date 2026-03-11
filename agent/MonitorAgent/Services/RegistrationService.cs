using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MonitorAgent.Models;

namespace MonitorAgent.Services;

public class RegistrationService
{
    private readonly ApiClient _apiClient;
    private readonly ILogger<RegistrationService> _logger;
    private const string StateFile = "agent-state.json";

    public RegistrationService(ApiClient apiClient, ILogger<RegistrationService> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    public async Task<(Guid ServerId, string ApiKey)?> EnsureRegisteredAsync(AgentConfig config)
    {
        // Try to load existing registration from state file
        if (File.Exists(StateFile))
        {
            try
            {
                var state = JsonSerializer.Deserialize<AgentState>(File.ReadAllText(StateFile));
                if (state?.ServerId != Guid.Empty && !string.IsNullOrEmpty(state?.ApiKey))
                {
                    _logger.LogInformation("Using existing registration. ServerId: {ServerId}", state.ServerId);
                    return (state.ServerId, state.ApiKey);
                }
            }
            catch { }
        }

        // If config has server ID and API key
        if (!string.IsNullOrEmpty(config.ServerId) && !string.IsNullOrEmpty(config.ApiKey))
        {
            if (Guid.TryParse(config.ServerId, out var serverId))
                return (serverId, config.ApiKey);
        }

        // Register with API
        _logger.LogInformation("Registering agent with API...");
        var request = new AgentRegisterRequest(
            MetricsCollector.GetHostname(),
            MetricsCollector.GetIpAddress(),
            MetricsCollector.GetOperatingSystem()
        );

        var response = await _apiClient.RegisterAsync(request);
        if (response == null)
        {
            _logger.LogError("Registration failed");
            return null;
        }

        // Save state
        var newState = new AgentState { ServerId = response.ServerId, ApiKey = response.ApiKey };
        File.WriteAllText(StateFile, JsonSerializer.Serialize(newState, new JsonSerializerOptions { WriteIndented = true }));
        _logger.LogInformation("Agent registered. ServerId: {ServerId}", response.ServerId);
        return (response.ServerId, response.ApiKey);
    }

    private class AgentState
    {
        public Guid ServerId { get; set; }
        public string ApiKey { get; set; } = string.Empty;
    }
}
