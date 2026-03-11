using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MonitorWeb.Domain.Entities;

namespace MonitorWeb.Application.Interfaces;

public interface IServerRepository
{
    Task<IEnumerable<Server>> GetAllAsync();
    Task<Server?> GetByIdAsync(Guid id);
    Task<Server?> GetByHostnameAsync(string hostname);
    Task<Server?> GetByApiKeyAsync(string apiKey);
    Task<Server> AddAsync(Server server);
    Task<Server> UpdateAsync(Server server);
    Task DeleteAsync(Guid id);
}
