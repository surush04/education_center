using EducationCenter.Application.DTOs.Permissions;
using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Entities;
using EducationCenter.Domain.Enums;
using EducationCenter.Domain.Security;
using EducationCenter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EducationCenter.Infrastructure.Services;

public class PermissionService : IPermissionService
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public PermissionService(ApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public PermissionCatalogDto GetCatalogForCurrentUser()
    {
        var role = _currentUser.Role ?? throw new UnauthorizedAccessException("Not authenticated.");
        var modules = BuildModules(ResolveCatalogRole(role));
        var current = _currentUser.Permissions.ToList();
        return new PermissionCatalogDto(modules, current);
    }

    public async Task<IReadOnlyList<ManageableUserDto>> GetManageableUsersAsync(
        UserRole targetRole, Guid? centerId, CancellationToken cancellationToken = default)
    {
        EnsureCanManageRole(targetRole);

        var query = _db.UserAccounts.AsQueryable().Where(u => u.IsActive && u.Role == targetRole);

        if (targetRole == UserRole.CenterAdmin)
        {
        if (_currentUser.Role != UserRole.Owner)
            throw new UnauthorizedAccessException("Only owner can manage center admins.");

        if (_currentUser.ActiveCenterId.HasValue)
            query = query.Where(u => u.CenterId == _currentUser.ActiveCenterId.Value);
        else if (centerId.HasValue)
            query = query.Where(u => u.CenterId == centerId.Value);
        }
        else if (targetRole == UserRole.Teacher)
        {
            if (_currentUser.Role is not (UserRole.Owner or UserRole.CenterAdmin))
                throw new UnauthorizedAccessException("Access denied.");

            var scopedCenter = _currentUser.Role == UserRole.Owner
                ? centerId ?? _currentUser.ActiveCenterId
                : _currentUser.CenterId;

            if (!scopedCenter.HasValue)
                throw new InvalidOperationException("Select a learning center first.");

            query = query.Where(u => u.CenterId == scopedCenter.Value);
        }

        var users = await query
            .Include(u => u.Teacher)
            .Include(u => u.Center)
            .OrderBy(u => u.Username)
            .ToListAsync(cancellationToken);

        return users.Select(u => new ManageableUserDto(
            u.Id,
            u.Username,
            ResolveDisplayName(u),
            u.Role.ToString(),
            u.CenterId,
            u.Center?.Name)).ToList();
    }

    public async Task<UserPermissionsDto?> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _db.UserAccounts
            .Include(u => u.Teacher)
            .Include(u => u.Center)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null) return null;

        EnsureCanManageUser(user);
        return MapUserPermissions(user);
    }

    public async Task<UserPermissionsDto> UpdateUserPermissionsAsync(
        Guid userId, UpdateUserPermissionsDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _db.UserAccounts
            .Include(u => u.Teacher)
            .Include(u => u.Center)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw new InvalidOperationException("User not found.");

        EnsureCanManageUser(user);

        var sanitized = PermissionResolver.SanitizeForRole(user.Role, dto.Permissions);
        user.PermissionsJson = sanitized.Count == 0
            ? null
            : PermissionResolver.Serialize(sanitized);

        if (user.Role == UserRole.Teacher)
            user.CanManagePayments = sanitized.Contains(PermissionKeys.FinanceCreate, StringComparer.OrdinalIgnoreCase)
                || sanitized.Contains(PermissionKeys.JournalPayments, StringComparer.OrdinalIgnoreCase);

        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return MapUserPermissions(user);
    }

    public bool CurrentUserHas(string permission) => _currentUser.HasPermission(permission);

    private void EnsureCanManageRole(UserRole targetRole)
    {
        if (_currentUser.Role == UserRole.Owner) return;

        if (_currentUser.Role == UserRole.CenterAdmin && targetRole == UserRole.Teacher
            && _currentUser.HasPermission(PermissionKeys.RolesManage))
            return;

        throw new UnauthorizedAccessException("You do not have permission to manage roles.");
    }

    private void EnsureCanManageUser(UserAccount target)
    {
        if (target.Role == UserRole.Owner)
            throw new UnauthorizedAccessException("Owner permissions cannot be changed.");

        if (_currentUser.Role == UserRole.Owner)
        {
            if (target.Role == UserRole.CenterAdmin) return;
            if (target.Role == UserRole.Teacher && target.CenterId == _currentUser.ActiveCenterId) return;
            throw new UnauthorizedAccessException("You can only manage admins or teachers in the active center.");
        }

        if (_currentUser.Role == UserRole.CenterAdmin
            && target.Role == UserRole.Teacher
            && target.CenterId == _currentUser.CenterId
            && _currentUser.HasPermission(PermissionKeys.RolesManage))
            return;

        throw new UnauthorizedAccessException("Access denied.");
    }

    private static UserRole ResolveCatalogRole(UserRole editorRole) => editorRole switch
    {
        UserRole.Owner => UserRole.CenterAdmin,
        UserRole.CenterAdmin => UserRole.Teacher,
        _ => UserRole.Teacher
    };

    private static UserPermissionsDto MapUserPermissions(UserAccount user)
    {
        var defaults = PermissionDefaults.ForRole(user.Role);
        var effective = PermissionResolver.Resolve(user);
        return new UserPermissionsDto(
            user.Id,
            user.Username,
            ResolveDisplayName(user),
            user.Role.ToString(),
            effective,
            defaults,
            !string.IsNullOrWhiteSpace(user.PermissionsJson));
    }

    private static string ResolveDisplayName(UserAccount user) =>
        user.Role switch
        {
            UserRole.Teacher when user.Teacher is not null => user.Teacher.FullName,
            UserRole.CenterAdmin => $"Admin — {user.Center?.Name ?? user.Username}",
            UserRole.Owner => "Owner",
            _ => user.Username
        };

    private static IReadOnlyList<PermissionModuleDto> BuildModules(UserRole targetRole)
    {
        var keys = PermissionDefaults.AssignableForRole(targetRole);
        var grouped = keys
            .GroupBy(k => k.Split('.')[0])
            .OrderBy(g => ModuleOrder(g.Key))
            .Select(g => new PermissionModuleDto(
                g.Key,
                ModuleLabel(g.Key),
                g.Select(k => new PermissionActionDto(k, ActionLabel(k), k.Split('.')[1])).ToList()))
            .ToList();
        return grouped;
    }

    private static int ModuleOrder(string module) => module switch
    {
        "dashboard" => 0,
        "students" => 1,
        "teachers" => 2,
        "courses" => 3,
        "leads" => 4,
        "finance" => 5,
        "calendar" => 6,
        "attendance" => 7,
        "journal" => 8,
        "roles" => 9,
        "centers" => 10,
        "admins" => 11,
        _ => 99
    };

    private static string ModuleLabel(string module) => module switch
    {
        "dashboard" => "Dashboard",
        "students" => "Донишҷӯён",
        "teachers" => "Омӯзгорон",
        "courses" => "Курсҳо",
        "leads" => "Лидҳо",
        "finance" => "Молия",
        "calendar" => "Тақвим",
        "attendance" => "Ҳузур",
        "journal" => "Журнал",
        "roles" => "Ролҳо",
        "centers" => "Марказҳо",
        "admins" => "Админҳо",
        _ => module
    };

    private static string ActionLabel(string key) => key.Split('.')[1] switch
    {
        "view" => "Дидан",
        "create" => "Илова",
        "edit" => "Тағйир",
        "delete" => "Нест кардан",
        "archive" => "Бойгонӣ",
        "permissions" => "Дастрасӣ",
        "manage" => "Идоракунӣ",
        "payments" => "Пардохт",
        _ => key
    };
}
