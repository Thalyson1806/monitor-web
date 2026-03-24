using Microsoft.AspNetCore.SignalR;
using MonitorWeb.Application.DTOs;
using MonitorWeb.Application.Interfaces;

namespace MonitorWeb.Infrastructure.Services;

public class CompositeNotificationService : INotificationService
{
    private readonly IHubContext<MonitorHub> _hub;
    private readonly EmailService _email;

    public CompositeNotificationService(IHubContext<MonitorHub> hub, EmailService email)
    {
        _hub = hub;
        _email = email;
    }

    public async Task NotifyMetricUpdateAsync(MetricDto metric)
        => await _hub.Clients.All.SendAsync("MetricUpdate", metric);

    public async Task NotifyAlertAsync(AlertDto alert)
    {
        await _hub.Clients.All.SendAsync("NewAlert", alert);
        await _email.SendAsync(
            $"[MonitorWeb] Alerta: {alert.Type} em {alert.ServerName}",
            $"""
            <h2 style="color:#ef4444">⚠️ Alerta MonitorWeb</h2>
            <table style="font-family:sans-serif;font-size:14px">
              <tr><td><b>Servidor:</b></td><td>{alert.ServerName}</td></tr>
              <tr><td><b>Tipo:</b></td><td>{alert.Type}</td></tr>
              <tr><td><b>Mensagem:</b></td><td>{alert.Message}</td></tr>
              <tr><td><b>Valor:</b></td><td>{alert.Value:F1}%</td></tr>
              <tr><td><b>Data/Hora:</b></td><td>{alert.CreatedAt:dd/MM/yyyy HH:mm:ss} UTC</td></tr>
            </table>
            <p style="font-size:12px;color:#888">MonitorWeb — Sistema de Monitoramento</p>
            """
        );
    }

    public async Task NotifyServerStatusChangeAsync(ServerDto server)
    {
        await _hub.Clients.All.SendAsync("ServerStatusChange", server);
        if (server.Status.ToString() == "Offline" || server.Status.Equals(1))
        {
            await _email.SendAsync(
                $"[MonitorWeb] Servidor OFFLINE: {server.Nickname}",
                $"""
                <h2 style="color:#ef4444">🔴 Servidor Offline</h2>
                <table style="font-family:sans-serif;font-size:14px">
                  <tr><td><b>Servidor:</b></td><td>{server.Nickname}</td></tr>
                  <tr><td><b>Hostname:</b></td><td>{server.Hostname}</td></tr>
                  <tr><td><b>IP:</b></td><td>{server.IpAddress}</td></tr>
                  <tr><td><b>Último contato:</b></td><td>{server.LastSeen:dd/MM/yyyy HH:mm:ss} UTC</td></tr>
                </table>
                <p style="font-size:12px;color:#888">MonitorWeb — Sistema de Monitoramento</p>
                """
            );
        }
    }
}
