
using HelpDeskPro.API.Data;
using HelpDeskPro.API.DTOs;
using HelpDeskPro.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskPro.API.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher<AppUser> _hasher;
    private readonly JwtService _jwtService;

    public AuthService(
        AppDbContext context,
        IPasswordHasher<AppUser> hasher,
        JwtService jwtService)
    {
        _context = context;
        _hasher = hasher;
        _jwtService = jwtService;
    }

    public async Task<UserResponse> RegisterAsync(RegisterRequest request)
    {
        var username = request.Username.Trim();

        if (await _context.Users.AnyAsync(u => u.Username == username))
        {
            throw new InvalidOperationException(
                "Username is already registered.");
        }

        var employeeRoleExists = await _context.Roles
            .AnyAsync(r => r.Id == 3 && r.Name == "Employee");

        if (!employeeRoleExists)
        {
            throw new InvalidOperationException(
                "Default Employee role is not configured.");
        }

        var user = new AppUser
        {
            Username = username,
            CreatedAt = DateTime.UtcNow,
            RoleId = 3
        };

        user.PasswordHash = _hasher.HashPassword(
            user, request.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return ToResponse(user);
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var username = request.Username.Trim();

        var user = await _context.Users
            .Include(u => u.Role)
            .SingleOrDefaultAsync(u => u.Username == username);

        if (user is null)
        {
            return null;
        }

        var result = _hasher.VerifyHashedPassword(
            user, user.PasswordHash, request.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        var token = _jwtService.GenerateToken(user);

        return new LoginResponse
        {
            Message = "Login successful.",
            Token = token,
            User = ToResponse(user)
        };
    }

    private static UserResponse ToResponse(AppUser user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            CreatedAt = user.CreatedAt
        };
    }
}
