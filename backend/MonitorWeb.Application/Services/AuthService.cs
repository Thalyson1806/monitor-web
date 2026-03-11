using System;
using System.Threading.Tasks;
using MonitorWeb.Application.DTOs;
using MonitorWeb.Application.Interfaces;
using MonitorWeb.Domain.Entities;

namespace MonitorWeb.Application.Services;

public class AuthService
{
    private readonly IUserRepository _userRepo;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository userRepo, ITokenService tokenService)
    {
        _userRepo = userRepo;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await _userRepo.GetByUsernameAsync(dto.Username);
        if (user == null) return null;
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash)) return null;
        var token = _tokenService.GenerateToken(user);
        return new AuthResponseDto(token, user.Username, user.Role);
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
    {
        var existing = await _userRepo.GetByUsernameAsync(dto.Username);
        if (existing != null) return null;

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = await _userRepo.AnyUsersAsync() ? "viewer" : "admin"
        };

        var created = await _userRepo.AddAsync(user);
        var token = _tokenService.GenerateToken(created);
        return new AuthResponseDto(token, created.Username, created.Role);
    }

    public async Task<AuthResponseDto?> InitAdminAsync(string username, string password)
    {
        if (await _userRepo.AnyUsersAsync()) return null;
        return await RegisterAsync(new RegisterDto(username, "admin@monitorweb.local", password));
    }
}
