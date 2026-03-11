using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MonitorWeb.Infrastructure.Services;

[Authorize]
public class MonitorHub : Hub
{
    // Real-time hub for broadcasting metrics, alerts, and server status changes
}
