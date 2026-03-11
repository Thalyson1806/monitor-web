using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MonitorWeb.Application.Interfaces;
using MonitorWeb.Domain.Entities;
using MonitorWeb.Infrastructure.Data;

namespace MonitorWeb.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _ctx;
    public UserRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<User?> GetByUsernameAsync(string username)
        => await _ctx.Users.FirstOrDefaultAsync(u => u.Username == username);

    public async Task<User?> GetByIdAsync(Guid id)
        => await _ctx.Users.FindAsync(id);

    public async Task<User> AddAsync(User user)
    {
        _ctx.Users.Add(user);
        await _ctx.SaveChangesAsync();
        return user;
    }

    public async Task<bool> AnyUsersAsync()
        => await _ctx.Users.AnyAsync();
}
