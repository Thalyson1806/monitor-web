using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MonitorWeb.Domain.Entities;

namespace MonitorWeb.Application.Interfaces;

public interface IAlertRepository
{
    Task<IEnumerable<Alert>> GetAllAsync(bool activeOnly = false);
    Task<IEnumerable<Alert>> GetByServerIdAsync(Guid serverId);
    Task<Alert?> GetActiveAlertAsync(Guid serverId, AlertType type);
    Task<Alert> AddAsync(Alert alert);
    Task<Alert> UpdateAsync(Alert alert);
}
