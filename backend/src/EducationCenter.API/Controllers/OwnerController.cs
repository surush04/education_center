using EducationCenter.Application.DTOs.Centers;
using EducationCenter.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationCenter.API.Controllers;

[ApiController]
[Route("api/owner")]
[Authorize(Roles = "Owner")]
public class OwnerController(IOwnerService ownerService) : ControllerBase
{
    [HttpGet("centers")]
    public async Task<IActionResult> GetCenters(CancellationToken cancellationToken)
        => Ok(await ownerService.GetCentersAsync(cancellationToken));

    [HttpPost("centers")]
    public async Task<IActionResult> CreateCenter([FromBody] CreateLearningCenterDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await ownerService.CreateCenterAsync(dto, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("centers/{centerId:guid}/admins")]
    public async Task<IActionResult> GetAdmins(Guid centerId, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await ownerService.GetCenterAdminsAsync(centerId, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("centers/{centerId:guid}/admins")]
    public async Task<IActionResult> CreateAdmin(Guid centerId, [FromBody] CreateCenterAdminDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await ownerService.CreateCenterAdminAsync(centerId, dto, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("centers/{centerId:guid}/admins/{adminId:guid}/credentials")]
    public async Task<IActionResult> UpdateAdminCredentials(
        Guid centerId, Guid adminId, [FromBody] UpdateCenterAdminCredentialsDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await ownerService.UpdateCenterAdminCredentialsAsync(centerId, adminId, dto, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
