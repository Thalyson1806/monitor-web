namespace MonitorWeb.Application.DTOs;

public record AgentRegisterDto(
    string Hostname,
    string IpAddress,
    string OperatingSystem
);

public record AgentRegisterResponseDto(
    System.Guid ServerId,
    string ApiKey
);
