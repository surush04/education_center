namespace EducationCenter.Application.DTOs.Courses;

public record ScheduleCalendarEntryDto(
    Guid GroupId,
    string CourseName,
    string GroupName,
    string TeacherName,
    string Day,
    string StartTime,
    string? EndTime,
    int StudentCount);
