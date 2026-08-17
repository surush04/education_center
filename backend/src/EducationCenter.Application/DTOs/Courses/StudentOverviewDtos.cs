namespace EducationCenter.Application.DTOs.Courses;

public record StudentOverviewDto(
    Guid EnrollmentId,
    Guid StudentId,
    Guid GroupId,
    string FirstName,
    string LastName,
    string? Phone,
    string CourseName,
    string TeacherName,
    string GroupName,
    decimal PaidAmount,
    decimal RemainingAmount,
    bool IsArchived,
    bool IsNewStudent);

public record UpdateGroupStudentDto(
    string FirstName,
    string LastName,
    string? Phone,
    string? Email,
    decimal? CustomMonthlyFee,
    DateTime? StartDate);
