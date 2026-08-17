using EducationCenter.Application.DTOs.Permissions;
using EducationCenter.Domain.Enums;

namespace EducationCenter.Application.Interfaces;

public interface IPermissionService
{
    PermissionCatalogDto GetCatalogForCurrentUser();
    Task<IReadOnlyList<ManageableUserDto>> GetManageableUsersAsync(UserRole targetRole, Guid? centerId, CancellationToken cancellationToken = default);
    Task<UserPermissionsDto?> GetUserPermissionsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<UserPermissionsDto> UpdateUserPermissionsAsync(Guid userId, UpdateUserPermissionsDto dto, CancellationToken cancellationToken = default);
    bool CurrentUserHas(string permission);
}
