using EducationCenter.Domain.Enums;

namespace EducationCenter.Application.DTOs.Teachers;

public record TeacherDto(
    Guid Id,
    Guid? UserAccountId,
    string FirstName,
    string LastName,
    string FullName,
    string? Phone,
    string? Subject,
    bool IsActive,
    bool ShowOnWebsite,
    bool HasLogin,
    string? Username,
    bool CanManagePayments,
    IReadOnlyList<TeacherGroupDto> Groups);

public record SetTeacherStatusDto(bool? IsActive, bool? ShowOnWebsite);

public record TeacherGroupDto(
    Guid Id,
    string Name,
    Guid CourseId,
    string CourseName);

public record CreateTeacherDto(
    string FirstName,
    string LastName,
    string? Phone,
    string? Subject,
    string Username,
    string Password,
    Guid? CenterId,
    IReadOnlyList<Guid>? GroupIds);

public record UpdateTeacherCredentialsDto(string Username, string Password);

public record AssignTeacherGroupsDto(IReadOnlyList<Guid> GroupIds);

public record SetTeacherPaymentAccessDto(bool CanManagePayments);

public record TeacherCabinetGroupDto(
    Guid GroupId,
    string GroupName,
    Guid CourseId,
    string CourseName,
    int StudentCount,
    string ScheduleDays,
    string StartTime,
    string? EndTime,
    string ScheduleLabel);

public record AttendanceStudentRowDto(
    Guid EnrollmentId,
    Guid StudentId,
    string StudentName,
    AttendanceStatus? Status,
    Guid? AttendanceRecordId);

public record GroupAttendanceDto(
    Guid GroupId,
    string GroupName,
    string CourseName,
    DateTime Date,
    IReadOnlyList<AttendanceStudentRowDto> Students);

public record SaveAttendanceItemDto(
    Guid EnrollmentId,
    AttendanceStatus Status,
    string? Note);

public record SaveGroupAttendanceDto(
    Guid GroupId,
    DateTime Date,
    IReadOnlyList<SaveAttendanceItemDto> Items);
