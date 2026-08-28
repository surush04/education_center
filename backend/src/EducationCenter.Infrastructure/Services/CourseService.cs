using System.Text.Json;
using EducationCenter.Application.DTOs.Courses;
using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Entities;
using EducationCenter.Domain.Enums;
using EducationCenter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EducationCenter.Infrastructure.Services;

public class CourseService : ICourseService
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public CourseService(ApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<CourseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var courses = await CenterScope.ApplyRequiredCenterFilter(
                _db.Courses,
                _currentUser,
                (q, centerId) => q.Where(c => c.CenterId == centerId))
            .Include(c => c.Groups).ThenInclude(g => g.Teacher)
            .Include(c => c.Groups).ThenInclude(g => g.Enrollments)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return courses.Select(MapCourse).ToList();
    }

    public async Task<CourseDto> CreateAsync(CreateCourseDto dto, CancellationToken cancellationToken = default)
    {
        var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.Id == dto.TeacherId, cancellationToken)
            ?? throw new InvalidOperationException("Teacher not found.");

        var filterCenterId = CenterScope.GetFilterCenterId(_currentUser);
        if (filterCenterId.HasValue && teacher.CenterId != filterCenterId.Value)
            throw new InvalidOperationException("Teacher not found.");

        var centerId = filterCenterId ?? teacher.CenterId;

        var normalized = ScheduleHelper.NormalizeDaySchedules(dto.DaySchedules);
        if (normalized.Count == 0)
            throw new InvalidOperationException("Schedule days are required.");

        var course = new Course
        {
            Name = dto.Name.Trim(),
            Description = dto.Description,
            DefaultMonthlyFee = dto.DefaultMonthlyFee,
            DurationMonths = dto.DurationMonths <= 0 ? 1 : dto.DurationMonths,
            IsArchived = false,
            CenterId = centerId
        };

        _db.Courses.Add(course);
        await _db.SaveChangesAsync(cancellationToken);

        var first = normalized[0];
        var group = new Group
        {
            Name = string.IsNullOrWhiteSpace(dto.GroupName) ? course.Name : dto.GroupName.Trim(),
            CourseId = course.Id,
            TeacherId = teacher.Id,
            ScheduleDays = string.Join(",", normalized.Select(d => d.Day)),
            StartTime = first.StartTime,
            EndTime = first.EndTime,
            DaySchedules = ScheduleHelper.Serialize(normalized),
            IsActive = true
        };

        _db.Groups.Add(group);
        await _db.SaveChangesAsync(cancellationToken);

        course = await _db.Courses
            .Include(c => c.Groups).ThenInclude(g => g.Teacher)
            .Include(c => c.Groups).ThenInclude(g => g.Enrollments)
            .FirstAsync(c => c.Id == course.Id, cancellationToken);

        return MapCourse(course);
    }

    public async Task ArchiveAsync(Guid courseId, CancellationToken cancellationToken = default)
    {
        var course = await CenterScope.ApplyRequiredCenterFilter(
                _db.Courses.Where(c => c.Id == courseId),
                _currentUser,
                (q, centerId) => q.Where(c => c.CenterId == centerId))
            .Include(c => c.Groups)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new InvalidOperationException("Course not found.");

        course.IsArchived = true;
        course.UpdatedAt = DateTime.UtcNow;
        foreach (var group in course.Groups)
        {
            group.IsActive = false;
            group.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    private static CourseDto MapCourse(Course course) => new(
        course.Id,
        course.Name,
        course.Description,
        course.DefaultMonthlyFee,
        course.DurationMonths,
        course.IsArchived,
        course.Groups.Select(g => new CourseGroupDto(
            g.Id,
            g.Name,
            g.TeacherId,
            g.Teacher?.FullName ?? string.Empty,
            g.ScheduleDays,
            g.StartTime,
            g.EndTime,
            ScheduleHelper.FormatGroupLabel(g),
            g.Enrollments.Count(e => e.Status == EnrollmentStatus.Active))).ToList());
}

public class GroupStudentService : IGroupStudentService
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;
    private readonly IFinanceService _financeService;

    public GroupStudentService(ApplicationDbContext db, ICurrentUserService currentUser, IFinanceService financeService)
    {
        _db = db;
        _currentUser = currentUser;
        _financeService = financeService;
    }

    public async Task<IReadOnlyList<GroupStudentDto>> GetGroupStudentsAsync(Guid groupId, CancellationToken cancellationToken = default)
    {
        await CenterScope.EnsureGroupAccessAsync(_db, _currentUser, groupId, cancellationToken);

        var enrollments = await _db.CourseEnrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .Where(e => e.GroupId == groupId && e.Status == EnrollmentStatus.Active)
            .OrderBy(e => e.Student.LastName).ThenBy(e => e.Student.FirstName)
            .ToListAsync(cancellationToken);

        return enrollments.Select(e => new GroupStudentDto(
            e.Id,
            e.StudentId,
            e.Student.FullName,
            e.Student.Phone,
            e.StartDate,
            e.CustomMonthlyFee ?? 0,
            e.IsNewStudent)).ToList();
    }

    public async Task<IReadOnlyList<StudentEnrollmentPickDto>> SearchStudentsForEnrollmentAsync(
        string? search, Guid? groupId, CancellationToken cancellationToken = default)
    {
        if (groupId.HasValue)
            await CenterScope.EnsureGroupAccessAsync(_db, _currentUser, groupId.Value, cancellationToken);

        var centerId = CenterScope.GetFilterCenterId(_currentUser);
        if (!centerId.HasValue && groupId.HasValue)
        {
            centerId = await _db.Groups
                .Where(g => g.Id == groupId.Value)
                .Select(g => (Guid?)g.Course.CenterId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        var query = centerId.HasValue
            ? _db.Students.Where(s => s.CenterId == centerId.Value)
            : _db.Students;
        if (!string.IsNullOrWhiteSpace(search))
        {
            var termLower = search.Trim().ToLower();
            query = query.Where(s =>
                s.FirstName.ToLower().Contains(termLower) ||
                s.LastName.ToLower().Contains(termLower) ||
                (s.FirstName + " " + s.LastName).ToLower().Contains(termLower) ||
                (s.Phone != null && s.Phone.ToLower().Contains(termLower)));
        }

        var limit = string.IsNullOrWhiteSpace(search) ? 1000 : 100;
        var students = await query
            .OrderBy(s => s.LastName).ThenBy(s => s.FirstName)
            .Take(limit)
            .ToListAsync(cancellationToken);

        if (students.Count == 0) return [];

        var studentIds = students.Select(s => s.Id).ToList();
        var activeEnrollments = await _db.CourseEnrollments
            .Include(e => e.Course)
            .Include(e => e.Group)
                .ThenInclude(g => g.Teacher)
            .Where(e => studentIds.Contains(e.StudentId) && e.Status == EnrollmentStatus.Active)
            .ToListAsync(cancellationToken);

        var inGroupIds = groupId.HasValue
            ? activeEnrollments.Where(e => e.GroupId == groupId).Select(e => e.StudentId).ToHashSet()
            : [];

        return students
            .Where(s => !inGroupIds.Contains(s.Id))
            .Select(s =>
            {
                var active = PickPrimaryActiveEnrollment(activeEnrollments.Where(e => e.StudentId == s.Id));
                return new StudentEnrollmentPickDto(
                    s.Id,
                    s.FullName,
                    s.Phone,
                    active?.Id,
                    active?.Course.Name,
                    active?.Group.Name,
                    active?.Group.Teacher?.FullName,
                    active?.Course.IsArchived ?? false);
            })
            .ToList();
    }

    private static CourseEnrollment? PickPrimaryActiveEnrollment(IEnumerable<CourseEnrollment> enrollments)
    {
        var list = enrollments.ToList();
        if (list.Count == 0) return null;
        return list
            .Where(e => !e.Course.IsArchived)
            .OrderByDescending(e => e.StartDate)
            .FirstOrDefault()
            ?? list.OrderByDescending(e => e.StartDate).First();
    }

    public async Task<GroupStudentDto> AddStudentToGroupAsync(Guid groupId, AddStudentToGroupDto dto, CancellationToken cancellationToken = default)
    {
        await CenterScope.EnsureGroupAccessAsync(_db, _currentUser, groupId, cancellationToken);

        var group = await _db.Groups.Include(g => g.Course)
            .FirstOrDefaultAsync(g => g.Id == groupId, cancellationToken)
            ?? throw new InvalidOperationException("Group not found.");

        var startDate = dto.StartDate?.Date ?? DateTime.UtcNow.Date;
        Student student;
        var isNewStudent = false;

        if (dto.ExistingStudentId.HasValue)
        {
            student = await _db.Students.FirstOrDefaultAsync(s => s.Id == dto.ExistingStudentId.Value, cancellationToken)
                ?? throw new InvalidOperationException("Student not found.");

            CenterScope.EnsureSameCenter(student.CenterId, group.Course.CenterId);

            var alreadyInGroup = await _db.CourseEnrollments.AnyAsync(
                e => e.GroupId == groupId && e.StudentId == student.Id && e.Status == EnrollmentStatus.Active,
                cancellationToken);
            if (alreadyInGroup)
                throw new InvalidOperationException("Student is already in this group.");

            if (dto.CompleteEnrollmentId.HasValue)
            {
                var previous = await _db.CourseEnrollments
                    .Include(e => e.Course)
                    .FirstOrDefaultAsync(
                        e => e.Id == dto.CompleteEnrollmentId.Value && e.StudentId == student.Id,
                        cancellationToken);
                if (previous is null)
                    throw new InvalidOperationException("Previous enrollment not found.");

                // Archived courses keep their historical student list unchanged.
                if (!previous.Course.IsArchived)
                {
                    previous.Status = EnrollmentStatus.Completed;
                    previous.CompletionPercent = 100;
                    previous.UpdatedAt = DateTime.UtcNow;
                }
            }
        }
        else
        {
            if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
                throw new InvalidOperationException("First and last name are required.");

            student = new Student
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Phone = dto.Phone,
                Email = dto.Email,
                IsActive = true,
                CenterId = group.Course.CenterId
            };

            _db.Students.Add(student);
            await _db.SaveChangesAsync(cancellationToken);
            isNewStudent = true;
        }

        var enrollment = new CourseEnrollment
        {
            StudentId = student.Id,
            CourseId = group.CourseId,
            GroupId = groupId,
            StartDate = startDate,
            EndDate = startDate.AddMonths(group.Course.DurationMonths - 1),
            CustomMonthlyFee = dto.CustomMonthlyFee,
            Status = EnrollmentStatus.Active,
            IsNewStudent = isNewStudent
        };

        _db.CourseEnrollments.Add(enrollment);
        await _db.SaveChangesAsync(cancellationToken);
        await _financeService.GeneratePaymentPeriodsForEnrollmentAsync(enrollment.Id, cancellationToken);

        return new GroupStudentDto(
            enrollment.Id,
            student.Id,
            student.FullName,
            student.Phone,
            enrollment.StartDate,
            dto.CustomMonthlyFee ?? 0,
            enrollment.IsNewStudent);
    }

    public async Task<GroupStudentDto> UpdateGroupStudentAsync(Guid enrollmentId, UpdateGroupStudentDto dto, CancellationToken cancellationToken = default)
    {
        var enrollment = await _db.CourseEnrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .Include(e => e.Group)
            .FirstOrDefaultAsync(e => e.Id == enrollmentId, cancellationToken)
            ?? throw new InvalidOperationException("Enrollment not found.");

        await CenterScope.EnsureGroupAccessAsync(_db, _currentUser, enrollment.GroupId, cancellationToken);

        if (string.IsNullOrWhiteSpace(dto.FirstName) || string.IsNullOrWhiteSpace(dto.LastName))
            throw new InvalidOperationException("First and last name are required.");

        enrollment.Student.FirstName = dto.FirstName.Trim();
        enrollment.Student.LastName = dto.LastName.Trim();
        enrollment.Student.Phone = dto.Phone;
        enrollment.Student.Email = dto.Email;
        enrollment.Student.UpdatedAt = DateTime.UtcNow;

        if (dto.CustomMonthlyFee.HasValue)
            enrollment.CustomMonthlyFee = dto.CustomMonthlyFee;
        if (dto.StartDate.HasValue)
            enrollment.StartDate = dto.StartDate.Value.Date;

        enrollment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        return new GroupStudentDto(
            enrollment.Id,
            enrollment.StudentId,
            enrollment.Student.FullName,
            enrollment.Student.Phone,
            enrollment.StartDate,
            enrollment.CustomMonthlyFee ?? 0,
            enrollment.IsNewStudent);
    }

    public async Task<IReadOnlyList<StudentOverviewDto>> GetStudentsOverviewAsync(CancellationToken cancellationToken = default)
    {
        var centerId = CenterScope.GetFilterCenterId(_currentUser);
        var enrollmentQuery = _db.CourseEnrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .Include(e => e.Group).ThenInclude(g => g.Teacher)
            .Include(e => e.PaymentPeriods)
            .Where(e => e.Status == EnrollmentStatus.Active || e.Status == EnrollmentStatus.Completed);
        if (centerId.HasValue)
            enrollmentQuery = enrollmentQuery.Where(e => e.Student.CenterId == centerId.Value);

        var enrollments = await enrollmentQuery.ToListAsync(cancellationToken);

        return enrollments
            .Select(e =>
            {
                var paid = e.PaymentPeriods.Sum(p => p.PaidAmount);
                var remaining = e.PaymentPeriods.Sum(p => p.RemainingAmount);
                return new StudentOverviewDto(
                    e.Id,
                    e.StudentId,
                    e.GroupId,
                    e.Student.FirstName,
                    e.Student.LastName,
                    e.Student.Phone,
                    e.Course.Name,
                    e.Group.Teacher.FullName,
                    e.Group.Name,
                    paid,
                    remaining,
                    e.Course.IsArchived || !e.Group.IsActive,
                    e.IsNewStudent);
            })
            .OrderBy(e => e.IsArchived)
            .ThenBy(e => e.PaidAmount)
            .ThenByDescending(e => e.RemainingAmount)
            .ThenBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .ToList();
    }
}

public static class ScheduleHelper
{
    public static readonly string[] DayOrder = ["Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"];

    private static readonly Dictionary<string, string> DayLabels = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Mon"] = "Душ",
        ["Tue"] = "Сеш",
        ["Wed"] = "Чор",
        ["Thu"] = "Пан",
        ["Fri"] = "Ҷум",
        ["Sat"] = "Шан",
        ["Sun"] = "Як"
    };

    private static readonly HashSet<string> ValidDays = new(StringComparer.OrdinalIgnoreCase)
    {
        "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun"
    };

    public static List<DayScheduleItemDto> NormalizeDaySchedules(IReadOnlyList<DayScheduleItemDto>? items)
    {
        if (items is null || items.Count == 0) return [];

        var map = new Dictionary<string, DayScheduleItemDto>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in items)
        {
            var day = item.Day?.Trim() ?? string.Empty;
            if (!ValidDays.Contains(day)) continue;

            var start = item.StartTime?.Trim();
            if (string.IsNullOrWhiteSpace(start)) continue;

            map[day] = new DayScheduleItemDto(day, start, string.IsNullOrWhiteSpace(item.EndTime) ? null : item.EndTime.Trim());
        }

        return DayOrder.Where(map.ContainsKey).Select(d => map[d]).ToList();
    }

    public static string Serialize(IReadOnlyList<DayScheduleItemDto> items) =>
        JsonSerializer.Serialize(items.Select(i => new { day = i.Day, start = i.StartTime, end = i.EndTime }));

    public static List<DayScheduleItemDto> Parse(string? json, string scheduleDays, string startTime, string? endTime)
    {
        if (!string.IsNullOrWhiteSpace(json))
        {
            try
            {
                var parsed = JsonSerializer.Deserialize<List<DayScheduleJson>>(json);
                if (parsed is { Count: > 0 })
                {
                    return NormalizeDaySchedules(parsed
                        .Select(p => new DayScheduleItemDto(p.day ?? string.Empty, p.start ?? string.Empty, p.end))
                        .ToList());
                }
            }
            catch (JsonException) { /* fallback below */ }
        }

        return scheduleDays.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(ValidDays.Contains)
            .Select(d => new DayScheduleItemDto(d, startTime, endTime))
            .ToList();
    }

    public static string FormatGroupLabel(Group group)
    {
        var items = Parse(group.DaySchedules, group.ScheduleDays, group.StartTime, group.EndTime);
        if (items.Count == 0) return string.Empty;

        var parts = items.Select(i =>
        {
            var label = DayLabels.TryGetValue(i.Day, out var l) ? l : i.Day;
            var time = i.EndTime is null ? i.StartTime : $"{i.StartTime}-{i.EndTime}";
            return $"{label} {time}";
        });
        return string.Join(", ", parts);
    }

    public static string FormatLabel(string scheduleDays, string startTime, string? endTime)
    {
        var items = Parse(null, scheduleDays, startTime, endTime);
        if (items.Count == 0) return string.Empty;

        var parts = items.Select(i =>
        {
            var label = DayLabels.TryGetValue(i.Day, out var l) ? l : i.Day;
            var time = i.EndTime is null ? i.StartTime : $"{i.StartTime}-{i.EndTime}";
            return $"{label} {time}";
        });
        return string.Join(", ", parts);
    }

    private sealed class DayScheduleJson
    {
        public string? day { get; set; }
        public string? start { get; set; }
        public string? end { get; set; }
    }
}
