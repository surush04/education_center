using EducationCenter.Application.DTOs.Courses;
using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Entities;
using EducationCenter.Domain.Enums;
using EducationCenter.Infrastructure.Persistence;
using EducationCenter.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EducationCenter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController(IGroupStudentService groupStudentService, ApplicationDbContext db, IFinanceService financeService) : ControllerBase
{
    [HttpGet("overview")]
    [Authorize(Roles = "CenterAdmin,Owner")]
    public async Task<IActionResult> GetOverview(CancellationToken cancellationToken)
        => Ok(await groupStudentService.GetStudentsOverviewAsync(cancellationToken));

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var students = await db.Students
            .OrderBy(s => s.LastName).ThenBy(s => s.FirstName)
            .Select(s => new { s.Id, s.FirstName, s.LastName, FullName = s.FirstName + " " + s.LastName, s.Phone, s.Email, s.IsActive })
            .ToListAsync(cancellationToken);
        return Ok(students);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var student = await db.Students
            .Where(s => s.Id == id)
            .Select(s => new { s.Id, s.FirstName, s.LastName, FullName = s.FirstName + " " + s.LastName, s.Phone, s.Email, s.IsActive })
            .FirstOrDefaultAsync(cancellationToken);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpGet("for-enrollment")]
    [Authorize(Roles = "CenterAdmin,Owner,Teacher")]
    public async Task<IActionResult> ForEnrollment(
        [FromQuery] string? search,
        [FromQuery] Guid? groupId,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await groupStudentService.SearchStudentsForEnrollmentAsync(search, groupId, cancellationToken));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Forbid(ex.Message);
        }
    }

    [HttpGet("{id:guid}/finance")]
    public async Task<IActionResult> GetFinance(Guid id, CancellationToken cancellationToken)
    {
        var result = await financeService.GetStudentFinanceAsync(id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}

[ApiController]
[Route("api/[controller]")]
public class CoursesController(ApplicationDbContext db, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var courses = await CenterScope.ApplyCenterFilter(
                db.Courses,
                currentUser,
                (query, centerId) => query.Where(c => c.CenterId == centerId))
            .OrderBy(c => c.Name)
            .Select(c => new { c.Id, c.Name, c.DefaultMonthlyFee, c.DurationMonths, c.IsArchived })
            .ToListAsync(cancellationToken);
        return Ok(courses);
    }
}

[ApiController]
[Route("api/[controller]")]
public class GroupsController(ApplicationDbContext db, ICurrentUserService currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var groups = await CenterScope.ApplyCenterFilter(
                db.Groups.Include(g => g.Course).Include(g => g.Teacher),
                currentUser,
                (query, centerId) => query.Where(g => g.Course.CenterId == centerId))
            .Select(g => new { g.Id, g.Name, g.CourseId, CourseName = g.Course.Name, g.TeacherId, TeacherName = g.Teacher.FirstName + " " + g.Teacher.LastName })
            .ToListAsync(cancellationToken);
        return Ok(groups);
    }
}

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController(ApplicationDbContext db, IFinanceService financeService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var items = await db.CourseEnrollments
            .Include(e => e.Student).Include(e => e.Course).Include(e => e.Group)
            .Select(e => new
            {
                e.Id,
                e.StudentId,
                StudentName = e.Student.FirstName + " " + e.Student.LastName,
                e.CourseId,
                CourseName = e.Course.Name,
                e.GroupId,
                GroupName = e.Group.Name,
                e.StartDate,
                e.EndDate,
                MonthlyFee = e.CustomMonthlyFee ?? e.Course.DefaultMonthlyFee,
                e.Status
            })
            .ToListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEnrollmentRequest request, CancellationToken cancellationToken)
    {
        var course = await db.Courses.FindAsync([request.CourseId], cancellationToken)
            ?? throw new InvalidOperationException("Course not found");

        var hadPriorEnrollments = await db.CourseEnrollments
            .AnyAsync(e => e.StudentId == request.StudentId, cancellationToken);

        var enrollment = new CourseEnrollment
        {
            StudentId = request.StudentId,
            CourseId = request.CourseId,
            GroupId = request.GroupId,
            StartDate = request.StartDate,
            EndDate = request.EndDate ?? request.StartDate.AddMonths(course.DurationMonths - 1),
            CustomMonthlyFee = request.CustomMonthlyFee,
            Status = EnrollmentStatus.Active,
            IsNewStudent = !hadPriorEnrollments
        };

        db.CourseEnrollments.Add(enrollment);
        await db.SaveChangesAsync(cancellationToken);
        await financeService.GeneratePaymentPeriodsForEnrollmentAsync(enrollment.Id, cancellationToken);
        return Ok(new { enrollment.Id });
    }
}

public record CreateEnrollmentRequest(Guid StudentId, Guid CourseId, Guid GroupId, DateTime StartDate, DateTime? EndDate, decimal? CustomMonthlyFee);

[ApiController]
[Route("api/dashboard")]
public class DashboardController(IFinanceService financeService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int? year, [FromQuery] int? month, [FromQuery] bool consolidated = false, CancellationToken cancellationToken = default)
        => Ok(await financeService.GetDashboardStatsAsync(year, month, consolidated, cancellationToken));
}
