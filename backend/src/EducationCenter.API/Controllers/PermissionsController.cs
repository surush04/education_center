using EducationCenter.Application.DTOs.Permissions;
using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationCenter.API.Controllers;

[ApiController]
[Route("api/permissions")]
[Authorize]
public class PermissionsController(IPermissionService permissionService) : ControllerBase
{
    [HttpGet("catalog")]
    public IActionResult GetCatalog()
        => Ok(permissionService.GetCatalogForCurrentUser());

    [HttpGet("manageable-users")]
    public async Task<IActionResult> GetManageableUsers(
        [FromQuery] UserRole role,
        [FromQuery] Guid? centerId,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await permissionService.GetManageableUsersAsync(role, centerId, cancellationToken));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("users/{userId:guid}")]
    public async Task<IActionResult> GetUserPermissions(Guid userId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await permissionService.GetUserPermissionsAsync(userId, cancellationToken);
            return result is null ? NotFound() : Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
    }

    [HttpPut("users/{userId:guid}")]
    public async Task<IActionResult> UpdateUserPermissions(
        Guid userId,
        [FromBody] UpdateUserPermissionsDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await permissionService.UpdateUserPermissionsAsync(userId, dto, cancellationToken));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
