using MonitorWeb.Domain.Entities;

namespace MonitorWeb.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
    string GenerateApiKey();
}
