using System;
using System.Threading.Tasks;
using MonitorWeb.Application.DTOs;

namespace MonitorWeb.Application.Interfaces;

public interface INotificationService
{
    Task NotifyMetricUpdateAsync(MetricDto metric);
    Task NotifyAlertAsync(AlertDto alert);
    Task NotifyServerStatusChangeAsync(ServerDto server);
}
