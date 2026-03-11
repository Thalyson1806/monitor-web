using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MonitorWeb.Application.DTOs;
using MonitorWeb.Application.Interfaces;
using MonitorWeb.Domain.Entities;

namespace MonitorWeb.Application.Services;

public class ServerService
{
    private readonly IServerRepository _serverRepo;
    private readonly IMetricRepository _metricRepo;
    private readonly ITokenService _tokenService;
    private readonly INotificationService _notificationService;

    public ServerService(
        IServerRepository serverRepo,
        IMetricRepository metricRepo,
        ITokenService tokenService,
        INotificationService notificationService)
    {
        _serverRepo = serverRepo;
        _metricRepo = metricRepo;
        _tokenService = tokenService;
        _notificationService = notificationService;
    }

    public async Task<IEnumerable<ServerDto>> GetAllAsync()
    {
        var servers = await _serverRepo.GetAllAsync();
        var result = new List<ServerDto>();
        foreach (var s in servers)
        {
            var lastMetric = await _metricRepo.GetLastByServerIdAsync(s.Id);
            result.Add(MapToDto(s, lastMetric));
        }
        return result;
    }

    public async Task<ServerDto?> GetByIdAsync(Guid id)
    {
        var server = await _serverRepo.GetByIdAsync(id);
        if (server == null) return null;
        var lastMetric = await _metricRepo.GetLastByServerIdAsync(id);
        return MapToDto(server, lastMetric);
    }

    public async Task<AgentRegisterResponseDto> RegisterAgentAsync(AgentRegisterDto dto)
    {
        var existing = await _serverRepo.GetByHostnameAsync(dto.Hostname);
        if (existing != null)
        {
            existing.IpAddress = dto.IpAddress;
            existing.OperatingSystem = dto.OperatingSystem;
            existing.Status = ServerStatus.Online;
            existing.LastSeen = DateTime.UtcNow;
            await _serverRepo.UpdateAsync(existing);
            return new AgentRegisterResponseDto(existing.Id, existing.ApiKey);
        }

        var server = new Server
        {
            Hostname = dto.Hostname,
            Nickname = dto.Hostname,
            IpAddress = dto.IpAddress,
            OperatingSystem = dto.OperatingSystem,
            Status = ServerStatus.Online,
            LastSeen = DateTime.UtcNow,
            ApiKey = _tokenService.GenerateApiKey()
        };

        var created = await _serverRepo.AddAsync(server);
        return new AgentRegisterResponseDto(created.Id, created.ApiKey);
    }

    public async Task<ServerDto?> UpdateNicknameAsync(Guid id, UpdateServerDto dto)
    {
        var server = await _serverRepo.GetByIdAsync(id);
        if (server == null) return null;
        server.Nickname = dto.Nickname;
        var updated = await _serverRepo.UpdateAsync(server);
        var lastMetric = await _metricRepo.GetLastByServerIdAsync(id);
        return MapToDto(updated, lastMetric);
    }

    public async Task CheckOfflineServersAsync()
    {
        var servers = await _serverRepo.GetAllAsync();
        var threshold = DateTime.UtcNow.AddMinutes(-2);
        foreach (var server in servers)
        {
            if (server.Status == ServerStatus.Online && server.LastSeen < threshold)
            {
                server.Status = ServerStatus.Offline;
                await _serverRepo.UpdateAsync(server);
                var lastMetric = await _metricRepo.GetLastByServerIdAsync(server.Id);
                await _notificationService.NotifyServerStatusChangeAsync(MapToDto(server, lastMetric));
            }
        }
    }

    private static ServerDto MapToDto(Server s, Metric? lastMetric) => new(
        s.Id, s.Hostname, s.Nickname, s.IpAddress, s.OperatingSystem,
        s.Status, s.LastSeen, s.CreatedAt,
        lastMetric == null ? null : new MetricDto(
            lastMetric.Id, lastMetric.ServerId,
            lastMetric.CpuUsage, lastMetric.RamUsage, lastMetric.RamTotal,
            lastMetric.DiskUsage, lastMetric.DiskTotal,
            lastMetric.NetworkIn, lastMetric.NetworkOut,
            lastMetric.Uptime, lastMetric.CollectedAt)
    );
}
