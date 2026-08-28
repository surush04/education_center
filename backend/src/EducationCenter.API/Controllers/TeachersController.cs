using EducationCenter.Application.DTOs.Teachers;
using EducationCenter.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationCenter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "CenterAdmin,Owner")]
public class TeachersController(ITeacherService teacherService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        => Ok(await teacherService.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTeacherDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await teacherService.CreateWithLoginAsync(dto, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/credentials")]
    public async Task<IActionResult> UpdateCredentials(Guid id, [FromBody] UpdateTeacherCredentialsDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await teacherService.UpdateCredentialsAsync(id, dto, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/groups")]
    public async Task<IActionResult> AssignGroups(Guid id, [FromBody] AssignTeacherGroupsDto dto, CancellationToken cancellationToken)
    {
        try
        {
            await teacherService.AssignGroupsAsync(id, dto, cancellationToken);
            return Ok(new { message = "Groups assigned." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/payment-access")]
    public async Task<IActionResult> SetPaymentAccess(Guid id, [FromBody] SetTeacherPaymentAccessDto dto, CancellationToken cancellationToken)
    {
        try
        {
            await teacherService.SetPaymentAccessAsync(id, dto, cancellationToken);
            return Ok(new { message = "Payment access updated." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> SetStatus(Guid id, [FromBody] SetTeacherStatusDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await teacherService.SetStatusAsync(id, dto, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

[ApiController]
[Route("api/teacher")]
[Authorize(Roles = "Teacher")]
public class TeacherCabinetController(ITeacherService teacherService) : ControllerBase
{
    [HttpGet("my-groups")]
    public async Task<IActionResult> GetMyGroups(CancellationToken cancellationToken)
        => Ok(await teacherService.GetMyGroupsAsync(cancellationToken));
}

[ApiController]
[Route("api/[controller]")]
public class AttendanceController(IAttendanceService attendanceService) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "CenterAdmin,Owner,Teacher")]
    public async Task<IActionResult> Get([FromQuery] Guid groupId, [FromQuery] DateTime date, CancellationToken cancellationToken)
    {
        try
        {
            var result = await attendanceService.GetGroupAttendanceAsync(groupId, date, cancellationToken);
            return result is null ? NotFound() : Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
    }

    [HttpPost]
    [Authorize(Roles = "CenterAdmin,Owner,Teacher")]
    public async Task<IActionResult> Save([FromBody] SaveGroupAttendanceDto dto, CancellationToken cancellationToken)
    {
        try
        {
            await attendanceService.SaveGroupAttendanceAsync(dto, cancellationToken);
            return Ok(new { message = "Attendance saved." });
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
