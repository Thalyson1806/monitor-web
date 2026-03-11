using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MonitorAgent.Models;
using MonitorAgent.Services;

namespace MonitorAgent;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly MetricsCollector _collector;
    private readonly ApiClient _apiClient;
    private readonly RegistrationService _registrationService;
    private readonly AgentConfig _config;
    private Guid _serverId;
    private string _apiKey = string.Empty;
    private bool _isRegistered = false;

    public Worker(
        ILogger<Worker> logger,
        MetricsCollector collector,
        ApiClient apiClient,
        RegistrationService registrationService,
        IOptions<AgentConfig> config)
    {
        _logger = logger;
        _collector = collector;
        _apiClient = apiClient;
        _registrationService = registrationService;
        _config = config.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("MonitorAgent started. API: {Url}", _config.ApiBaseUrl);
        _logger.LogInformation("Hostname: {Hostname} | IP: {IP} | OS: {OS}",
            MetricsCollector.GetHostname(),
            MetricsCollector.GetIpAddress(),
            MetricsCollector.GetOperatingSystem());

        // Register with API
        while (!stoppingToken.IsCancellationRequested && !_isRegistered)
        {
            var result = await _registrationService.EnsureRegisteredAsync(_config);
            if (result.HasValue)
            {
                _serverId = result.Value.ServerId;
                _apiKey = result.Value.ApiKey;
                _isRegistered = true;
                _logger.LogInformation("Registration successful. ServerId: {ServerId}", _serverId);
            }
            else
            {
                _logger.LogWarning("Registration failed. Retrying in 30 seconds...");
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }

        // Main collection loop
        _logger.LogInformation("Starting metric collection every {Interval} seconds", _config.CollectIntervalSeconds);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var metrics = await _collector.CollectAsync();

                _logger.LogDebug("Metrics: CPU={CPU:F1}% RAM={RAM:F1}MB/{RamTotal:F1}MB Disk={Disk:F1}GB/{DiskTotal:F1}GB Net\u2193{NetIn:F1}KB/s \u2191{NetOut:F1}KB/s Uptime={Uptime}s",
                    metrics.CpuUsage,
                    metrics.RamUsageBytes / 1024 / 1024,
                    metrics.RamTotalBytes / 1024 / 1024,
                    metrics.DiskUsageBytes / 1024 / 1024 / 1024,
                    metrics.DiskTotalBytes / 1024 / 1024 / 1024,
                    metrics.NetworkInBytes / 1024,
                    metrics.NetworkOutBytes / 1024,
                    metrics.UptimeSeconds);

                var payload = new MetricPayload(
                    metrics.CpuUsage,
                    metrics.RamUsageBytes,
                    metrics.RamTotalBytes,
                    metrics.DiskUsageBytes,
                    metrics.DiskTotalBytes,
                    metrics.NetworkInBytes,
                    metrics.NetworkOutBytes,
                    metrics.UptimeSeconds
                );

                var success = await _apiClient.SendMetricAsync(_apiKey, payload);
                if (!success)
                    _logger.LogWarning("Failed to send metrics to API");
                else
                    _logger.LogInformation("Metrics sent successfully at {Time}", DateTime.UtcNow);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in metric collection loop");
            }

            await Task.Delay(TimeSpan.FromSeconds(_config.CollectIntervalSeconds), stoppingToken);
        }
    }
}
