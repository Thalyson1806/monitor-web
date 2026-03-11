using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MonitorWeb.Application.Interfaces;
using MonitorWeb.Domain.Entities;
using MonitorWeb.Infrastructure.Data;

namespace MonitorWeb.Infrastructure.Repositories;

public class ServerRepository : IServerRepository
{
    private readonly AppDbContext _ctx;
    public ServerRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Server>> GetAllAsync()
        => await _ctx.Servers.ToListAsync();

    public async Task<Server?> GetByIdAsync(Guid id)
        => await _ctx.Servers.FindAsync(id);

    public async Task<Server?> GetByHostnameAsync(string hostname)
        => await _ctx.Servers.FirstOrDefaultAsync(s => s.Hostname == hostname);

    public async Task<Server?> GetByApiKeyAsync(string apiKey)
        => await _ctx.Servers.FirstOrDefaultAsync(s => s.ApiKey == apiKey);

    public async Task<Server> AddAsync(Server server)
    {
        _ctx.Servers.Add(server);
        await _ctx.SaveChangesAsync();
        return server;
    }

    public async Task<Server> UpdateAsync(Server server)
    {
        _ctx.Servers.Update(server);
        await _ctx.SaveChangesAsync();
        return server;
    }

    public async Task DeleteAsync(Guid id)
    {
        var server = await _ctx.Servers.FindAsync(id);
        if (server != null)
        {
            _ctx.Servers.Remove(server);
            await _ctx.SaveChangesAsync();
        }
    }
}
