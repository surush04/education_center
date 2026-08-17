using System.Security.Claims;
using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Enums;
using EducationCenter.Domain.Security;
using Microsoft.AspNetCore.Http;

namespace EducationCenter.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private IReadOnlyList<string>? _permissions;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        => _httpContextAccessor = httpContextAccessor;

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public string UserName => User?.Identity?.Name ?? "system";

    public Guid? UserId
    {
        get
        {
            var sub = User?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User?.FindFirstValue(ClaimTypes.Name)
                ?? User?.FindFirstValue("sub");
            return Guid.TryParse(sub, out var id) ? id : null;
        }
    }

    public UserRole? Role
    {
        get
        {
            var role = User?.FindFirstValue(ClaimTypes.Role);
            return Enum.TryParse<UserRole>(role, out var parsed) ? parsed : null;
        }
    }

    public Guid? TeacherId
    {
        get
        {
            var value = User?.FindFirstValue("teacherId");
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }

    public Guid? CenterId
    {
        get
        {
            var value = User?.FindFirstValue("centerId");
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }

    public Guid? ActiveCenterId
    {
        get
        {
            if (Role != UserRole.Owner) return null;
            var header = _httpContextAccessor.HttpContext?.Request.Headers["X-Center-Id"].FirstOrDefault();
            return Guid.TryParse(header, out var id) ? id : null;
        }
    }

    public bool CanManagePayments
    {
        get
        {
            if (Role is UserRole.Owner or UserRole.CenterAdmin) return true;
            var value = User?.FindFirstValue("canManagePayments");
            return string.Equals(value, "true", StringComparison.OrdinalIgnoreCase)
                || HasPermission(PermissionKeys.FinanceCreate)
                || HasPermission(PermissionKeys.JournalPayments);
        }
    }

    public IReadOnlyList<string> Permissions => _permissions ??= LoadPermissions();

    public bool HasPermission(string permission)
    {
        if (Role == UserRole.Owner) return true;
        return Permissions.Contains(permission, StringComparer.OrdinalIgnoreCase);
    }

    private IReadOnlyList<string> LoadPermissions()
    {
        if (Role == UserRole.Owner)
            return PermissionKeys.All;

        var claim = User?.FindFirstValue("permissions");
        if (string.IsNullOrWhiteSpace(claim))
            return [];

        return claim.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
