using System;
using MonitorWeb.Domain.Entities;

namespace MonitorWeb.Application.DTOs;

public record AlertDto(
    Guid Id,
    Guid ServerId,
    string ServerName,
    AlertType Type,
    AlertStatus Status,
    string Message,
    double Value,
    DateTime CreatedAt,
    DateTime? ResolvedAt
);
