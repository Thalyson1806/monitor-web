using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MonitorWeb.Application.Interfaces;
using MonitorWeb.Domain.Entities;
using MonitorWeb.Infrastructure.Data;

namespace MonitorWeb.Infrastructure.Repositories;

public class AlertRepository : IAlertRepository
{
    private readonly AppDbContext _ctx;
    public AlertRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Alert>> GetAllAsync(bool activeOnly = false)
    {
        var q = _ctx.Alerts.AsQueryable();
        if (activeOnly) q = q.Where(a => a.Status == AlertStatus.Active);
        return await q.OrderByDescending(a => a.CreatedAt).ToListAsync();
    }

    public async Task<IEnumerable<Alert>> GetByServerIdAsync(Guid serverId)
        => await _ctx.Alerts
            .Where(a => a.ServerId == serverId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

    public async Task<Alert?> GetActiveAlertAsync(Guid serverId, AlertType type)
        => await _ctx.Alerts.FirstOrDefaultAsync(a =>
            a.ServerId == serverId && a.Type == type && a.Status == AlertStatus.Active);

    public async Task<Alert> AddAsync(Alert alert)
    {
        _ctx.Alerts.Add(alert);
        await _ctx.SaveChangesAsync();
        return alert;
    }

    public async Task<Alert> UpdateAsync(Alert alert)
    {
        _ctx.Alerts.Update(alert);
        await _ctx.SaveChangesAsync();
        return alert;
    }
}
