using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MonitorWeb.Application.Services;

namespace MonitorWeb.Infrastructure.BackgroundServices;

public class ServerHealthCheckService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<ServerHealthCheckService> _logger;

    public ServerHealthCheckService(IServiceProvider services, ILogger<ServerHealthCheckService> logger)
    {
        _services = services;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _services.CreateScope();
                var serverService = scope.ServiceProvider.GetRequiredService<ServerService>();
                await serverService.CheckOfflineServersAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking server health");
            }
            await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken);
        }
    }
}
