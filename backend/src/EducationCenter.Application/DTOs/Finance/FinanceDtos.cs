using EducationCenter.Domain.Enums;

namespace EducationCenter.Application.DTOs.Finance;

public record PaymentPeriodDto(
    Guid Id,
    Guid StudentId,
    string StudentName,
    Guid CourseEnrollmentId,
    string CourseName,
    string GroupName,
    int Year,
    int Month,
    string MonthLabel,
    decimal RequiredAmount,
    decimal PaidAmount,
    decimal RemainingAmount,
    decimal OverpaidAmount,
    PaymentStatus Status,
    DateTime DueDate);

public record PaymentPeriodDetailDto(
    Guid Id,
    Guid StudentId,
    string StudentName,
    Guid CourseEnrollmentId,
    string CourseName,
    int Year,
    int Month,
    string MonthLabel,
    decimal RequiredAmount,
    decimal PaidAmount,
    decimal RemainingAmount,
    decimal OverpaidAmount,
    PaymentStatus Status,
    DateTime DueDate,
    IReadOnlyList<PaymentTransactionDto> Transactions);

public record CreatePaymentPeriodDto(
    Guid CourseEnrollmentId,
    int Year,
    int Month,
    decimal? RequiredAmount);

public record UpdatePaymentPeriodDto(
    decimal? RequiredAmount,
    DateTime? DueDate);

public record PaymentTransactionDto(
    Guid Id,
    Guid StudentId,
    string StudentName,
    Guid CourseEnrollmentId,
    string CourseName,
    Guid PaymentPeriodId,
    int Year,
    int Month,
    decimal Amount,
    DateTime PaymentDate,
    PaymentMethod PaymentMethod,
    string? Note,
    string CreatedBy,
    DateTime CreatedAt);

public record CreatePaymentTransactionDto(
    Guid PaymentPeriodId,
    decimal Amount,
    DateTime PaymentDate,
    PaymentMethod PaymentMethod,
    string? Note);

public record PaymentJournalColumnDto(int Year, int Month, string Label);

public record PaymentJournalCellDto(
    Guid? PaymentPeriodId,
    int Year,
    int Month,
    decimal RequiredAmount,
    decimal PaidAmount,
    decimal RemainingAmount,
    PaymentStatus Status,
    string DisplayText,
    bool HasPeriod);

public record PaymentJournalRowDto(
    Guid StudentId,
    string StudentName,
    Guid CourseEnrollmentId,
    string CourseName,
    IReadOnlyList<PaymentJournalCellDto> Cells);

public record PaymentJournalDto(
    IReadOnlyList<PaymentJournalColumnDto> Columns,
    IReadOnlyList<PaymentJournalRowDto> Rows);

public record StudentFinanceSummaryDto(
    Guid StudentId,
    string StudentName,
    IReadOnlyList<StudentEnrollmentFinanceDto> Enrollments,
    decimal TotalRequired,
    decimal TotalPaid,
    decimal TotalDebt);

public record StudentEnrollmentFinanceDto(
    Guid EnrollmentId,
    string CourseName,
    decimal MonthlyFee,
    decimal TotalRequired,
    decimal TotalPaid,
    decimal TotalDebt,
    IReadOnlyList<PaymentPeriodDto> PaymentHistory);

public record DebtItemDto(
    Guid StudentId,
    string StudentName,
    Guid CourseEnrollmentId,
    string CourseName,
    decimal Debt,
    decimal OverdueDebt,
    decimal CurrentDebt,
    PaymentStatus WorstStatus);

public record DebtSummaryDto(
    decimal TotalDebt,
    int NumberOfDebtors,
    decimal OverdueDebt,
    decimal CurrentDebt,
    IReadOnlyList<DebtItemDto> Items);

public record FinanceDashboardDto(
    decimal ExpectedThisMonth,
    decimal CollectedThisMonth,
    decimal OutstandingDebt,
    int OverduePayments,
    int StudentsWithDebt,
    IReadOnlyList<MonthlyChartPointDto> MonthlyRevenue,
    IReadOnlyList<MonthlyChartPointDto> MonthlyExpectedRevenue,
    IReadOnlyList<MonthlyChartPointDto> OutstandingDebtTrend,
    PaidUnpaidStudentsDto PaidUnpaidStudents,
    int NewStudentsThisMonth,
    int ContinuingStudentsThisMonth,
    IReadOnlyList<MonthlyChartPointDto> MonthlyNewStudents);

public record MonthlyChartPointDto(string Label, decimal Amount);

public record PaidUnpaidStudentsDto(int PaidStudents, int PartialStudents, int UnpaidStudents);

public record FinanceReportDto(
    int Year,
    int? Month,
    decimal TotalExpected,
    decimal TotalCollected,
    decimal TotalOutstanding,
    int TransactionCount,
    IReadOnlyList<PaymentTransactionDto> Transactions);

public record FinanceFilterDto(
    int? Year,
    int? Month,
    Guid? CourseId,
    Guid? GroupId,
    Guid? StudentId,
    Guid? TeacherId,
    PaymentStatus? Status,
    PaymentMethod? PaymentMethod,
    DateTime? DateFrom,
    DateTime? DateTo,
    bool Consolidated = false);
