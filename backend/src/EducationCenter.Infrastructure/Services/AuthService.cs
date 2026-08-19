using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EducationCenter.Application.DTOs.Auth;
using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Entities;
using EducationCenter.Domain.Enums;
using EducationCenter.Domain.Security;
using EducationCenter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace EducationCenter.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _configuration;

    public AuthService(ApplicationDbContext db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await _db.UserAccounts
            .Include(u => u.Teacher)
            .Include(u => u.Center)
            .FirstOrDefaultAsync(u => u.Username == request.Username && u.IsActive, cancellationToken);

        if (user is null || !PasswordHasher.Verify(request.Password, user.PasswordHash))
            return null;

        var permissions = PermissionResolver.Resolve(user);
        var (displayName, centerName) = await ResolveNamesAsync(user, cancellationToken);
        var expires = DateTime.UtcNow.AddHours(12);
        var token = GenerateToken(user, displayName, permissions, expires);

        return new LoginResponseDto(
            token, expires, user.Role, user.Username, displayName, user.TeacherId,
            user.CenterId, centerName,
            user.Role is UserRole.Owner or UserRole.CenterAdmin || user.CanManagePayments
                || permissions.Contains(PermissionKeys.FinanceCreate)
                || permissions.Contains(PermissionKeys.JournalPayments),
            permissions);
    }

    public async Task<UserProfileDto?> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _db.UserAccounts
            .Include(u => u.Teacher)
            .Include(u => u.Center)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null) return null;

        var permissions = PermissionResolver.Resolve(user);
        var (displayName, centerName) = await ResolveNamesAsync(user, cancellationToken);

        return new UserProfileDto(
            user.Id, user.Username, user.Role, displayName, user.TeacherId,
            user.CenterId, centerName,
            user.Role is UserRole.Owner or UserRole.CenterAdmin || user.CanManagePayments
                || permissions.Contains(PermissionKeys.FinanceCreate)
                || permissions.Contains(PermissionKeys.JournalPayments),
            permissions);
    }

    private async Task<(string displayName, string? centerName)> ResolveNamesAsync(
        UserAccount user, CancellationToken cancellationToken)
    {
        if (user.Role == UserRole.Teacher && user.Teacher is not null)
            return (user.Teacher.FullName, user.Center?.Name);

        if (user.Role == UserRole.CenterAdmin)
            return ($"Admin — {user.Center?.Name ?? "Center"}", user.Center?.Name);

        if (user.Role == UserRole.Owner)
            return ("Owner", null);

        return ("User", user.Center?.Name);
    }

    private string GenerateToken(UserAccount user, string displayName, IReadOnlyList<string> permissions, DateTime expires)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(GetJwtKey()));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.UniqueName, user.Username),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, user.Role.ToString()),
            new("displayName", displayName),
            new("permissions", string.Join(',', permissions))
        };

        if (user.TeacherId.HasValue)
            claims.Add(new Claim("teacherId", user.TeacherId.Value.ToString()));

        if (user.CenterId.HasValue)
            claims.Add(new Claim("centerId", user.CenterId.Value.ToString()));

        var canManagePayments = user.Role is UserRole.Owner or UserRole.CenterAdmin || user.CanManagePayments
            || permissions.Contains(PermissionKeys.FinanceCreate)
            || permissions.Contains(PermissionKeys.JournalPayments);

        claims.Add(new Claim("canManagePayments", canManagePayments.ToString().ToLowerInvariant()));

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GetJwtKey()
    {
        var key = _configuration["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(key))
            key = "EducationCenterRenderProductionKey2026ChangeMeInDashboard!";
        return key;
    }
}

public static class PasswordHasher
{
    public static string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password);

    public static bool Verify(string password, string hash) =>
        BCrypt.Net.BCrypt.Verify(password, hash);
}
