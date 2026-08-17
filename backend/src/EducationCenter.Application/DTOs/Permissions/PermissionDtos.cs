namespace EducationCenter.Application.DTOs.Permissions;

public record PermissionModuleDto(
    string Module,
    string Label,
    IReadOnlyList<PermissionActionDto> Actions);

public record PermissionActionDto(
    string Key,
    string Label,
    string Action);

public record UserPermissionsDto(
    Guid UserId,
    string Username,
    string DisplayName,
    string Role,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<string> Defaults,
    bool UsesCustomPermissions);

public record ManageableUserDto(
    Guid UserId,
    string Username,
    string DisplayName,
    string Role,
    Guid? CenterId,
    string? CenterName);

public record UpdateUserPermissionsDto(IReadOnlyList<string> Permissions);

public record PermissionCatalogDto(
    IReadOnlyList<PermissionModuleDto> Modules,
    IReadOnlyList<string> CurrentUserPermissions);
