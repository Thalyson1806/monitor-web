using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using MonitorWeb.Application.DTOs;
using MonitorWeb.Application.Interfaces;

namespace MonitorWeb.Infrastructure.Services;

public class SignalRNotificationService : INotificationService
{
    private readonly IHubContext<MonitorHub> _hub;
    public SignalRNotificationService(IHubContext<MonitorHub> hub) => _hub = hub;

    public async Task NotifyMetricUpdateAsync(MetricDto metric)
        => await _hub.Clients.All.SendAsync("MetricUpdate", metric);

    public async Task NotifyAlertAsync(AlertDto alert)
        => await _hub.Clients.All.SendAsync("NewAlert", alert);

    public async Task NotifyServerStatusChangeAsync(ServerDto server)
        => await _hub.Clients.All.SendAsync("ServerStatusChange", server);
}
