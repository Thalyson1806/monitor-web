using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MonitorWeb.Application.Interfaces;
using MonitorWeb.Domain.Entities;
using MonitorWeb.Infrastructure.Data;

namespace MonitorWeb.Infrastructure.Repositories;

public class MetricRepository : IMetricRepository
{
    private readonly AppDbContext _ctx;
    public MetricRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Metric>> GetByServerIdAsync(Guid serverId, int limit = 100)
        => await _ctx.Metrics
            .Where(m => m.ServerId == serverId)
            .OrderByDescending(m => m.CollectedAt)
            .Take(limit)
            .ToListAsync();

    public async Task<Metric?> GetLastByServerIdAsync(Guid serverId)
        => await _ctx.Metrics
            .Where(m => m.ServerId == serverId)
            .OrderByDescending(m => m.CollectedAt)
            .FirstOrDefaultAsync();

    public async Task<Metric> AddAsync(Metric metric)
    {
        _ctx.Metrics.Add(metric);
        await _ctx.SaveChangesAsync();
        return metric;
    }

    public async Task DeleteOldMetricsAsync(DateTime before)
    {
        var old = _ctx.Metrics.Where(m => m.CollectedAt < before);
        _ctx.Metrics.RemoveRange(old);
        await _ctx.SaveChangesAsync();
    }
}
