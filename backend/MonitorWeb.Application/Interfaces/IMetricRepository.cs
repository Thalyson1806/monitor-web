using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MonitorWeb.Domain.Entities;

namespace MonitorWeb.Application.Interfaces;

public interface IMetricRepository
{
    Task<IEnumerable<Metric>> GetByServerIdAsync(Guid serverId, int limit = 100);
    Task<Metric?> GetLastByServerIdAsync(Guid serverId);
    Task<Metric> AddAsync(Metric metric);
    Task DeleteOldMetricsAsync(DateTime before);
}
