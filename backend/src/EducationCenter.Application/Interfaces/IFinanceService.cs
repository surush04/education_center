using EducationCenter.Application.DTOs.Finance;

namespace EducationCenter.Application.Interfaces;

public interface IFinanceService
{
    Task<IReadOnlyList<PaymentPeriodDto>> GetPaymentPeriodsAsync(FinanceFilterDto filter, CancellationToken cancellationToken = default);
    Task<PaymentPeriodDetailDto?> GetPaymentPeriodByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PaymentPeriodDto> CreatePaymentPeriodAsync(CreatePaymentPeriodDto dto, CancellationToken cancellationToken = default);
    Task<PaymentPeriodDto> UpdatePaymentPeriodAsync(Guid id, UpdatePaymentPeriodDto dto, CancellationToken cancellationToken = default);
    Task<PaymentTransactionDto> CreatePaymentTransactionAsync(CreatePaymentTransactionDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PaymentTransactionDto>> GetPaymentTransactionsAsync(FinanceFilterDto filter, CancellationToken cancellationToken = default);
    Task<PaymentJournalDto> GetPaymentJournalAsync(FinanceFilterDto filter, CancellationToken cancellationToken = default);
    Task<StudentFinanceSummaryDto?> GetStudentFinanceAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task<StudentFinanceSummaryDto?> GetStudentFinanceHistoryAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task<DebtSummaryDto> GetDebtsAsync(FinanceFilterDto filter, CancellationToken cancellationToken = default);
    Task<FinanceReportDto> GetReportsAsync(FinanceFilterDto filter, CancellationToken cancellationToken = default);
    Task<FinanceDashboardDto> GetDashboardStatsAsync(int? year, int? month, bool consolidated = false, CancellationToken cancellationToken = default);
    Task GeneratePaymentPeriodsForEnrollmentAsync(Guid enrollmentId, CancellationToken cancellationToken = default);
    Task RefreshOverdueStatusesAsync(CancellationToken cancellationToken = default);
}
