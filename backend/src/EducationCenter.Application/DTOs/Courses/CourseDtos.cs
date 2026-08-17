namespace EducationCenter.Application.DTOs.Courses;

public record DayScheduleItemDto(string Day, string StartTime, string? EndTime);

public record CourseGroupDto(
    Guid GroupId,
    string GroupName,
    Guid TeacherId,
    string TeacherName,
    string ScheduleDays,
    string StartTime,
    string? EndTime,
    string ScheduleLabel,
    int StudentCount);

public record CourseDto(
    Guid Id,
    string Name,
    string? Description,
    decimal DefaultMonthlyFee,
    int DurationMonths,
    bool IsArchived,
    IReadOnlyList<CourseGroupDto> Groups);

public record CreateCourseDto(
    string Name,
    string? Description,
    decimal DefaultMonthlyFee,
    int DurationMonths,
    Guid TeacherId,
    string? GroupName,
    IReadOnlyList<DayScheduleItemDto> DaySchedules);

public record GroupStudentDto(
    Guid EnrollmentId,
    Guid StudentId,
    string StudentName,
    string? Phone,
    DateTime StartDate,
    decimal MonthlyFee,
    bool IsNewStudent);

public record AddStudentToGroupDto(
    string FirstName,
    string LastName,
    string? Phone,
    string? Email,
    DateTime? StartDate,
    decimal? CustomMonthlyFee,
    Guid? ExistingStudentId = null,
    Guid? CompleteEnrollmentId = null);

public record StudentEnrollmentPickDto(
    Guid StudentId,
    string FullName,
    string? Phone,
    Guid? ActiveEnrollmentId,
    string? ActiveCourseName,
    string? ActiveGroupName,
    string? ActiveTeacherName,
    bool ActiveCourseIsArchived);
