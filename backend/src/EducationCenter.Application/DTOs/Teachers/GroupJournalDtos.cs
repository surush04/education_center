using EducationCenter.Domain.Enums;

namespace EducationCenter.Application.DTOs.Teachers;

public record GroupJournalColumnDto(
    DateTime Date,
    string Label);

public record GroupJournalAttendanceCellDto(
    DateTime Date,
    AttendanceStatus? Status,
    string? Note,
    Guid? AttendanceRecordId);

public record GroupJournalPaymentDto(
    Guid? PaymentPeriodId,
    decimal RequiredAmount,
    decimal PaidAmount,
    decimal RemainingAmount,
    PaymentStatus Status,
    string DisplayText);

public record GroupJournalRowDto(
    Guid EnrollmentId,
    Guid StudentId,
    string StudentName,
    string FirstName,
    string LastName,
    string? Phone,
    string? Email,
    decimal? CustomMonthlyFee,
    DateTime StartDate,
    IReadOnlyList<GroupJournalAttendanceCellDto> AttendanceCells,
    GroupJournalPaymentDto Payment,
    string? Notes,
    int? CompletionPercent);

public record GroupJournalDto(
    Guid GroupId,
    string GroupName,
    string CourseName,
    bool IsArchived,
    IReadOnlyList<GroupJournalColumnDto> Columns,
    IReadOnlyList<GroupJournalRowDto> Rows);

public record SaveJournalAttendanceCellDto(
    Guid EnrollmentId,
    DateTime Date,
    AttendanceStatus? Status,
    string? Note,
    bool Clear = false);

public record UpdateEnrollmentJournalDto(
    string? Notes,
    int? CompletionPercent);
