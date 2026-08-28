using EducationCenter.Application.DTOs.Courses;
using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Enums;
using EducationCenter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EducationCenter.Infrastructure.Services;

public class ScheduleService : IScheduleService
{
    private readonly ApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public ScheduleService(ApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<ScheduleCalendarEntryDto>> GetCalendarAsync(CancellationToken cancellationToken = default)
    {
        var centerId = CenterScope.GetFilterCenterId(_currentUser);
        var groupQuery = _db.Groups
            .Include(g => g.Course)
            .Include(g => g.Teacher)
            .Include(g => g.Enrollments)
            .Where(g => g.IsActive && !g.Course.IsArchived);
        if (centerId.HasValue)
            groupQuery = groupQuery.Where(g => g.Course.CenterId == centerId.Value);

        var groups = await groupQuery.ToListAsync(cancellationToken);

        var entries = new List<ScheduleCalendarEntryDto>();
        foreach (var group in groups)
        {
            var studentCount = group.Enrollments.Count(e => e.Status == EnrollmentStatus.Active);
            var slots = ScheduleHelper.Parse(group.DaySchedules, group.ScheduleDays, group.StartTime, group.EndTime);
            foreach (var slot in slots)
            {
                entries.Add(new ScheduleCalendarEntryDto(
                    group.Id,
                    group.Course.Name,
                    group.Name,
                    group.Teacher.FullName,
                    slot.Day,
                    slot.StartTime,
                    slot.EndTime,
                    studentCount));
            }
        }

        return entries
            .OrderBy(e => Array.IndexOf(ScheduleHelper.DayOrder, e.Day))
            .ThenBy(e => e.StartTime)
            .ToList();
    }
}
