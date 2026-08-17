using EducationCenter.Application.DTOs.Teachers;
using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Entities;
using EducationCenter.Domain.Enums;
using EducationCenter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EducationCenter.Infrastructure.Services;

public class GroupJournalService : IGroupJournalService
{
    private const int MinVisibleColumns = 5;
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    private static readonly Dictionary<string, DayOfWeek> DayMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Mon"] = DayOfWeek.Monday,
        ["Tue"] = DayOfWeek.Tuesday,
        ["Wed"] = DayOfWeek.Wednesday,
        ["Thu"] = DayOfWeek.Thursday,
        ["Fri"] = DayOfWeek.Friday,
        ["Sat"] = DayOfWeek.Saturday,
        ["Sun"] = DayOfWeek.Sunday
    };

    public GroupJournalService(ApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<GroupJournalDto?> GetGroupJournalAsync(Guid groupId, CancellationToken cancellationToken = default)
    {
        await CenterScope.EnsureGroupAccessAsync(_db, _currentUser, groupId, cancellationToken);

        var group = await _db.Groups.Include(g => g.Course)
            .FirstOrDefaultAsync(g => g.Id == groupId, cancellationToken);
        if (group is null) return null;

        var enrollments = await _db.CourseEnrollments
            .Include(e => e.Student)
            .Include(e => e.PaymentPeriods)
            .Where(e => e.GroupId == groupId && e.Status == EnrollmentStatus.Active)
            .OrderBy(e => e.Student.LastName).ThenBy(e => e.Student.FirstName)
            .ToListAsync(cancellationToken);

        var enrollmentIds = enrollments.Select(e => e.Id).ToList();
        var studentCount = enrollments.Count;

        var startDate = enrollments.Count > 0
            ? enrollments.Min(e => e.StartDate.Date)
            : group.CreatedAt.Date;

        var scheduledDays = ParseScheduleDays(group.ScheduleDays);
        var courseEnd = enrollments.Count > 0
            ? enrollments.Max(e => e.EndDate.Date)
            : startDate.AddMonths(group.Course.DurationMonths);

        var allScheduledDates = GenerateScheduledDates(scheduledDays, startDate, courseEnd).ToList();

        var attendanceRecords = await _db.AttendanceRecords
            .Where(a => a.GroupId == groupId)
            .ToListAsync(cancellationToken);

        var maxFullyMarkedIndex = -1;
        for (var i = 0; i < allScheduledDates.Count; i++)
        {
            if (IsDateFullyMarked(allScheduledDates[i], enrollmentIds, studentCount, attendanceRecords))
                maxFullyMarkedIndex = i;
        }

        // Always show min 5 columns; when a column is fully marked, show one more empty column.
        // Use max index (not consecutive) so clearing an earlier day does not hide later columns.
        var visibleCount = Math.Max(MinVisibleColumns, maxFullyMarkedIndex + 2);
        var allDates = allScheduledDates.ToList();
        if (allDates.Count < visibleCount)
        {
            var cursor = allDates.Count > 0 ? allDates[^1].AddDays(1) : startDate;
            while (allDates.Count < visibleCount)
            {
                var next = GetNextScheduledDate(scheduledDays, cursor);
                allDates.Add(next);
                cursor = next.AddDays(1);
            }
        }

        var columns = allDates.Take(visibleCount).ToList();
        var columnDtos = columns.Select(d => new GroupJournalColumnDto(d, d.ToString("dd.MM"))).ToList();

        var now = DateTime.UtcNow;
        var rows = enrollments.Select(enrollment =>
        {
            var recordLookup = attendanceRecords
                .Where(a => a.CourseEnrollmentId == enrollment.Id)
                .ToDictionary(a => a.Date.Date);

            var cells = columns.Select(date =>
            {
                recordLookup.TryGetValue(date.Date, out var record);
                return new GroupJournalAttendanceCellDto(
                    date,
                    record?.Status,
                    record?.Note,
                    record?.Id);
            }).ToList();

            var period = enrollment.PaymentPeriods
                .FirstOrDefault(p => p.Year == now.Year && p.Month == now.Month);

            var payment = period is null
                ? new GroupJournalPaymentDto(null, 0, 0, 0, PaymentStatus.Unpaid, "Негирифт")
                : new GroupJournalPaymentDto(
                    period.Id,
                    period.RequiredAmount,
                    period.PaidAmount,
                    period.RemainingAmount,
                    period.Status,
                    BuildPaymentDisplay(period));

            return new GroupJournalRowDto(
                enrollment.Id,
                enrollment.StudentId,
                enrollment.Student.FullName,
                enrollment.Student.FirstName,
                enrollment.Student.LastName,
                enrollment.Student.Phone,
                enrollment.Student.Email,
                enrollment.CustomMonthlyFee,
                enrollment.StartDate,
                cells,
                payment,
                enrollment.Notes,
                enrollment.CompletionPercent);
        }).ToList();

        return new GroupJournalDto(
            group.Id,
            group.Name,
            group.Course.Name,
            group.Course.IsArchived || !group.IsActive,
            columnDtos,
            rows);
    }

    public async Task SaveAttendanceCellAsync(Guid groupId, SaveJournalAttendanceCellDto dto, CancellationToken cancellationToken = default)
    {
        await CenterScope.EnsureGroupAccessAsync(_db, _currentUser, groupId, cancellationToken);

        var day = dto.Date.Date;
        var enrollment = await _db.CourseEnrollments
            .FirstOrDefaultAsync(e => e.Id == dto.EnrollmentId && e.GroupId == groupId, cancellationToken)
            ?? throw new InvalidOperationException("Invalid enrollment for this group.");

        var record = await _db.AttendanceRecords
            .FirstOrDefaultAsync(a => a.CourseEnrollmentId == enrollment.Id && a.Date == day, cancellationToken);

        if (dto.Clear)
        {
            if (record is not null)
                _db.AttendanceRecords.Remove(record);
            await _db.SaveChangesAsync(cancellationToken);
            return;
        }

        if (!dto.Status.HasValue)
            throw new InvalidOperationException("Status is required unless clearing.");

        if (record is null)
        {
            _db.AttendanceRecords.Add(new AttendanceRecord
            {
                CourseEnrollmentId = enrollment.Id,
                GroupId = groupId,
                StudentId = enrollment.StudentId,
                Date = day,
                Status = dto.Status.Value,
                Note = dto.Note,
                MarkedBy = _currentUser.UserName
            });
        }
        else
        {
            record.Status = dto.Status.Value;
            record.Note = dto.Note;
            record.MarkedBy = _currentUser.UserName;
            record.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateEnrollmentJournalAsync(Guid enrollmentId, UpdateEnrollmentJournalDto dto, CancellationToken cancellationToken = default)
    {
        var enrollment = await _db.CourseEnrollments
            .Include(e => e.Group)
            .FirstOrDefaultAsync(e => e.Id == enrollmentId, cancellationToken)
            ?? throw new InvalidOperationException("Enrollment not found.");

        await CenterScope.EnsureGroupAccessAsync(_db, _currentUser, enrollment.GroupId, cancellationToken);

        enrollment.Notes = dto.Notes;
        if (dto.CompletionPercent.HasValue)
        {
            enrollment.CompletionPercent = Math.Clamp(dto.CompletionPercent.Value, 0, 100);
            if (enrollment.CompletionPercent == 100)
                enrollment.Status = EnrollmentStatus.Completed;
        }

        enrollment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
    }

    private static HashSet<DayOfWeek> ParseScheduleDays(string scheduleDays)
    {
        var set = scheduleDays.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(d => DayMap.TryGetValue(d, out var day) ? day : (DayOfWeek?)null)
            .Where(d => d.HasValue)
            .Select(d => d!.Value)
            .ToHashSet();
        return set.Count > 0 ? set : [DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday];
    }

    private static IEnumerable<DateTime> GenerateScheduledDates(HashSet<DayOfWeek> days, DateTime from, DateTime until)
    {
        for (var d = from.Date; d <= until.Date; d = d.AddDays(1))
        {
            if (days.Contains(d.DayOfWeek))
                yield return d;
        }
    }

    private static DateTime GetNextScheduledDate(HashSet<DayOfWeek> days, DateTime from)
    {
        var d = from.Date;
        for (var i = 0; i < 14; i++)
        {
            if (days.Contains(d.DayOfWeek))
                return d;
            d = d.AddDays(1);
        }
        return from.Date;
    }

    private static bool IsDateFullyMarked(
        DateTime date,
        IReadOnlyList<Guid> enrollmentIds,
        int studentCount,
        IReadOnlyList<AttendanceRecord> records)
    {
        if (studentCount == 0) return false;
        var marked = records.Count(r =>
            r.Date.Date == date.Date &&
            enrollmentIds.Contains(r.CourseEnrollmentId) &&
            (r.Status == AttendanceStatus.Present || r.Status == AttendanceStatus.Absent));
        return marked >= studentCount;
    }

    private static string BuildPaymentDisplay(PaymentPeriod period) =>
        period.PaidAmount > 0
            ? period.Status == PaymentStatus.Paid
                ? $"Гирифт · {period.PaidAmount:0} TJS"
                : $"Гирифт · {period.PaidAmount:0}/{period.RequiredAmount:0} TJS"
            : "Негирифт";
}
