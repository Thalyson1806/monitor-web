using System;
using MonitorWeb.Domain.Entities;

namespace MonitorWeb.Application.DTOs;

public record ServerDto(
    Guid Id,
    string Hostname,
    string Nickname,
    string IpAddress,
    string OperatingSystem,
    ServerStatus Status,
    DateTime LastSeen,
    DateTime CreatedAt,
    MetricDto? LastMetric
);

public record CreateServerDto(
    string Hostname,
    string IpAddress,
    string OperatingSystem
);

public record UpdateServerDto(
    string Nickname
);
