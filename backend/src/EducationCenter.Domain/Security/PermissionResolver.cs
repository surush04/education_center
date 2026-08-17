using System.Text.Json;
using EducationCenter.Domain.Entities;
using EducationCenter.Domain.Enums;

namespace EducationCenter.Domain.Security;

public static class PermissionResolver
{
    public static IReadOnlyList<string> Resolve(UserAccount user)
    {
        if (user.Role == UserRole.Owner)
            return PermissionKeys.All;

        if (string.IsNullOrWhiteSpace(user.PermissionsJson))
            return PermissionDefaults.ForRole(user.Role);

        try
        {
            var custom = JsonSerializer.Deserialize<List<string>>(user.PermissionsJson);
            if (custom is null || custom.Count == 0)
                return PermissionDefaults.ForRole(user.Role);

            var allowed = PermissionDefaults.AssignableForRole(user.Role).ToHashSet(StringComparer.OrdinalIgnoreCase);
            return custom
                .Where(p => allowed.Contains(p))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch
        {
            return PermissionDefaults.ForRole(user.Role);
        }
    }

    public static bool HasPermission(UserAccount user, string permission)
    {
        if (user.Role == UserRole.Owner) return true;
        return Resolve(user).Contains(permission, StringComparer.OrdinalIgnoreCase);
    }

    public static IReadOnlyList<string> SanitizeForRole(UserRole role, IEnumerable<string> permissions)
    {
        var allowed = PermissionDefaults.AssignableForRole(role).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return permissions
            .Where(p => allowed.Contains(p))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(p => p)
            .ToList();
    }

    public static string Serialize(IEnumerable<string> permissions) =>
        JsonSerializer.Serialize(permissions.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(p => p).ToList());
}
