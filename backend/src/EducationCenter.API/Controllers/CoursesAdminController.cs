using EducationCenter.Application.DTOs.Courses;
using EducationCenter.Application.DTOs.Teachers;
using EducationCenter.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationCenter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "CenterAdmin,Owner")]
public class CoursesAdminController(ICourseService courseService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        => Ok(await courseService.GetAllAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCourseDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await courseService.CreateAsync(dto, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{courseId:guid}/archive")]
    public async Task<IActionResult> Archive(Guid courseId, CancellationToken cancellationToken)
    {
        try
        {
            await courseService.ArchiveAsync(courseId, cancellationToken);
            return Ok(new { message = "Course archived." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

[ApiController]
[Route("api/groups")]
public class GroupStudentsController(
    IGroupStudentService groupStudentService,
    IGroupJournalService groupJournalService) : ControllerBase
{
    [HttpGet("{groupId:guid}/students")]
    [Authorize(Roles = "CenterAdmin,Owner,Teacher")]
    public async Task<IActionResult> GetStudents(Guid groupId, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await groupStudentService.GetGroupStudentsAsync(groupId, cancellationToken));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
    }

    [HttpPost("{groupId:guid}/students")]
    [Authorize(Roles = "CenterAdmin,Owner,Teacher")]
    public async Task<IActionResult> AddStudent(Guid groupId, [FromBody] AddStudentToGroupDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await groupStudentService.AddStudentToGroupAsync(groupId, dto, cancellationToken));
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

    [HttpGet("{groupId:guid}/journal")]
    [Authorize(Roles = "CenterAdmin,Owner,Teacher")]
    public async Task<IActionResult> GetJournal(Guid groupId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await groupJournalService.GetGroupJournalAsync(groupId, cancellationToken);
            return result is null ? NotFound() : Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpPost("{groupId:guid}/journal/attendance")]
    [Authorize(Roles = "CenterAdmin,Owner,Teacher")]
    public async Task<IActionResult> SaveAttendanceCell(Guid groupId, [FromBody] SaveJournalAttendanceCellDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var journal = await groupJournalService.SaveAttendanceCellAsync(groupId, dto, cancellationToken);
            return journal is null ? NotFound() : Ok(journal);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("enrollments/{enrollmentId:guid}/student")]
    [Authorize(Roles = "CenterAdmin,Owner,Teacher")]
    public async Task<IActionResult> UpdateStudent(Guid enrollmentId, [FromBody] UpdateGroupStudentDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await groupStudentService.UpdateGroupStudentAsync(enrollmentId, dto, cancellationToken));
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

    [HttpPut("enrollments/{enrollmentId:guid}/journal")]
    [Authorize(Roles = "CenterAdmin,Owner,Teacher")]
    public async Task<IActionResult> UpdateEnrollmentJournal(Guid enrollmentId, [FromBody] UpdateEnrollmentJournalDto dto, CancellationToken cancellationToken)
    {
        try
        {
            await groupJournalService.UpdateEnrollmentJournalAsync(enrollmentId, dto, cancellationToken);
            return Ok(new { message = "Updated." });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
