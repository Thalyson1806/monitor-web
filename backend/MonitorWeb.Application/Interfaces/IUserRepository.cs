using System;
using System.Threading.Tasks;
using MonitorWeb.Domain.Entities;

namespace MonitorWeb.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByIdAsync(Guid id);
    Task<User> AddAsync(User user);
    Task<bool> AnyUsersAsync();
}
