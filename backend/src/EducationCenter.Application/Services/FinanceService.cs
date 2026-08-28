using System.Globalization;
using System.Text.Json;
using EducationCenter.Application.DTOs.Finance;
using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Entities;
using EducationCenter.Domain.Enums;
using EducationCenter.Domain.Security;
using Microsoft.EntityFrameworkCore;

namespace EducationCenter.Application.Services;

public class FinanceService : IFinanceService
{
    private readonly DbContext _db;
    private readonly IAuditService _auditService;
    private readonly ICurrentUserService _currentUser;

    public FinanceService(DbContext db, IAuditService auditService, ICurrentUserService currentUser)
    {
        _db = db;
        _auditService = auditService;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<PaymentPeriodDto>> GetPaymentPeriodsAsync(FinanceFilterDto filter, CancellationToken cancellationToken = default)
    {
        EnsureCanViewFinance();
        await RefreshOverdueStatusesAsync(cancellationToken);
        var query = BuildPaymentPeriodQuery(filter);
        var items = await query.OrderBy(p => p.Year).ThenBy(p => p.Month).ToListAsync(cancellationToken);
        return items.Select(MapPeriod).ToList();
    }

    public async Task<PaymentPeriodDetailDto?> GetPaymentPeriodByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        EnsureCanViewFinance();
        await RefreshOverdueStatusesAsync(cancellationToken);
        var period = await PaymentPeriodQuery().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (period is null) return null;

        var transactions = await _db.Set<PaymentTransaction>()
            .Include(t => t.Student)
            .Include(t => t.CourseEnrollment).ThenInclude(e => e.Course)
            .Where(t => t.PaymentPeriodId == id)
            .OrderByDescending(t => t.PaymentDate)
            .ToListAsync(cancellationToken);

        return new PaymentPeriodDetailDto(
            period.Id,
            period.StudentId,
            period.Student.FullName,
            period.CourseEnrollmentId,
            period.CourseEnrollment.Course.Name,
            period.Year,
            period.Month,
            MonthLabel(period.Year, period.Month),
            period.RequiredAmount,
            period.PaidAmount,
            period.RemainingAmount,
            period.OverpaidAmount,
            period.Status,
            period.DueDate,
            transactions.Select(MapTransaction).ToList());
    }

    public async Task<PaymentPeriodDto> CreatePaymentPeriodAsync(CreatePaymentPeriodDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureCanManagePaymentsAsync(cancellationToken);
        var enrollment = await _db.Set<CourseEnrollment>()
            .Include(e => e.Student)
            .Include(e => e.Course)
            .Include(e => e.Group)
            .FirstOrDefaultAsync(e => e.Id == dto.CourseEnrollmentId, cancellationToken)
            ?? throw new InvalidOperationException("Enrollment not found.");

        var exists = await _db.Set<PaymentPeriod>()
            .AnyAsync(p => p.CourseEnrollmentId == dto.CourseEnrollmentId && p.Year == dto.Year && p.Month == dto.Month, cancellationToken);
        if (exists) throw new InvalidOperationException("Payment period already exists for this month.");

        var required = dto.RequiredAmount ?? enrollment.MonthlyFee;
        var period = new PaymentPeriod
        {
            StudentId = enrollment.StudentId,
            CourseEnrollmentId = enrollment.Id,
            Year = dto.Year,
            Month = dto.Month,
            RequiredAmount = required,
            PaidAmount = 0,
            RemainingAmount = required,
            Status = PaymentStatus.Unpaid,
            DueDate = new DateTime(dto.Year, dto.Month, 10)
        };

        _db.Set<PaymentPeriod>().Add(period);
        await _db.SaveChangesAsync(cancellationToken);
        await _auditService.LogAsync(nameof(PaymentPeriod), period.Id, "Create", null,
            JsonSerializer.Serialize(new { period.Year, period.Month, period.RequiredAmount, period.DueDate }),
            _currentUser.UserName, cancellationToken);

        period.Student = enrollment.Student;
        period.CourseEnrollment = enrollment;
        return MapPeriod(period);
    }

    public async Task<PaymentPeriodDto> UpdatePaymentPeriodAsync(Guid id, UpdatePaymentPeriodDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureCanManagePaymentsAsync(cancellationToken);
        var period = await PaymentPeriodQuery().FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new InvalidOperationException("Payment period not found.");

        var old = JsonSerializer.Serialize(new { period.RequiredAmount, period.DueDate });

        if (dto.RequiredAmount.HasValue)
        {
            if (dto.RequiredAmount.Value < 0) throw new InvalidOperationException("Required amount cannot be negative.");
            period.RequiredAmount = dto.RequiredAmount.Value;
        }

        if (dto.DueDate.HasValue) period.DueDate = dto.DueDate.Value;

        var paid = await _db.Set<PaymentTransaction>()
            .Where(t => t.PaymentPeriodId == period.Id)
            .SumAsync(t => t.Amount, cancellationToken);
        period.PaidAmount = paid;
        ApplyPeriodTotals(period);
        period.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        await _auditService.LogAsync(nameof(PaymentPeriod), period.Id, "Update", old, JsonSerializer.Serialize(new { period.RequiredAmount, period.DueDate, period.PaidAmount, period.RemainingAmount, period.Status }), _currentUser.UserName, cancellationToken);
        return MapPeriod(period);
    }

    public async Task<PaymentTransactionDto> CreatePaymentTransactionAsync(CreatePaymentTransactionDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureCanManagePaymentsAsync(cancellationToken);
        if (dto.Amount <= 0) throw new InvalidOperationException("Payment amount must be greater than zero.");

        var period = await PaymentPeriodQuery().FirstOrDefaultAsync(p => p.Id == dto.PaymentPeriodId, cancellationToken)
            ?? throw new InvalidOperationException("Payment period not found.");

        var remainingBefore = period.RemainingAmount;
        if (remainingBefore <= 0 && period.OverpaidAmount > 0)
            throw new InvalidOperationException("This period is already fully paid. Overpayment is recorded separately.");

        var applicableAmount = Math.Min(dto.Amount, remainingBefore);
        var overpayment = dto.Amount - applicableAmount;

        var transaction = new PaymentTransaction
        {
            StudentId = period.StudentId,
            CourseEnrollmentId = period.CourseEnrollmentId,
            PaymentPeriodId = period.Id,
            Amount = dto.Amount,
            PaymentDate = dto.PaymentDate,
            PaymentMethod = dto.PaymentMethod,
            Note = overpayment > 0
                ? AppendNote(dto.Note, $"Overpayment: {overpayment:N2} TJS")
                : dto.Note,
            CreatedBy = _currentUser.UserName
        };

        _db.Set<PaymentTransaction>().Add(transaction);
        var existingPaid = await _db.Set<PaymentTransaction>()
            .Where(t => t.PaymentPeriodId == period.Id)
            .SumAsync(t => t.Amount, cancellationToken);
        period.PaidAmount = existingPaid + dto.Amount;
        ApplyPeriodTotals(period);
        period.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(nameof(PaymentTransaction), transaction.Id, "Create", null,
            JsonSerializer.Serialize(new { transaction.Amount, transaction.PaymentDate, transaction.PaymentMethod, transaction.Note }),
            _currentUser.UserName, cancellationToken);
        await _auditService.LogAsync(nameof(PaymentPeriod), period.Id, "PaymentApplied", null, JsonSerializer.Serialize(new { period.PaidAmount, period.RemainingAmount, period.OverpaidAmount, period.Status }), _currentUser.UserName, cancellationToken);

        transaction.Student = period.Student;
        transaction.CourseEnrollment = period.CourseEnrollment;
        transaction.PaymentPeriod = period;
        return MapTransaction(transaction);
    }

    public async Task<IReadOnlyList<PaymentTransactionDto>> GetPaymentTransactionsAsync(FinanceFilterDto filter, CancellationToken cancellationToken = default)
    {
        EnsureCanViewFinance();
        var query = ApplyCenterScope(_db.Set<PaymentTransaction>()
            .Include(t => t.Student)
            .Include(t => t.CourseEnrollment).ThenInclude(e => e.Course)
            .Include(t => t.PaymentPeriod)
            .AsQueryable(), filter.Consolidated);

        query = ApplyTransactionFilters(query, filter);
        var items = await query.OrderByDescending(t => t.PaymentDate).ThenByDescending(t => t.CreatedAt).ToListAsync(cancellationToken);
        return items.Select(MapTransaction).ToList();
    }

    public async Task<PaymentJournalDto> GetPaymentJournalAsync(FinanceFilterDto filter, CancellationToken cancellationToken = default)
    {
        EnsureCanViewFinance();
        await RefreshOverdueStatusesAsync(cancellationToken);

        var year = filter.Year ?? DateTime.UtcNow.Year;
        var month = filter.Month ?? DateTime.UtcNow.Month;
        var start = new DateTime(year, month, 1);
        var columns = Enumerable.Range(0, 5)
            .Select(i => start.AddMonths(i))
            .Select(d => new PaymentJournalColumnDto(d.Year, d.Month, d.ToString("MMM", CultureInfo.InvariantCulture)))
            .ToList();

        var enrollmentsQuery = ApplyCenterScope(_db.Set<CourseEnrollment>()
            .Include(e => e.Student)
            .Include(e => e.Course)
            .Include(e => e.Group)
            .Where(e => e.Status == EnrollmentStatus.Active || e.PaymentPeriods.Any()), filter.Consolidated);

        if (filter.CourseId.HasValue) enrollmentsQuery = enrollmentsQuery.Where(e => e.CourseId == filter.CourseId);
        if (filter.GroupId.HasValue) enrollmentsQuery = enrollmentsQuery.Where(e => e.GroupId == filter.GroupId);
        if (filter.StudentId.HasValue) enrollmentsQuery = enrollmentsQuery.Where(e => e.StudentId == filter.StudentId);
        if (filter.TeacherId.HasValue) enrollmentsQuery = enrollmentsQuery.Where(e => e.Group.TeacherId == filter.TeacherId);

        var enrollments = await enrollmentsQuery.ToListAsync(cancellationToken);
        var enrollmentIds = enrollments.Select(e => e.Id).ToList();

        var periods = await _db.Set<PaymentPeriod>()
            .Where(p => enrollmentIds.Contains(p.CourseEnrollmentId))
            .ToListAsync(cancellationToken);

        var periodLookup = periods.ToDictionary(p => (p.CourseEnrollmentId, p.Year, p.Month));

        var rows = enrollments.Select(enrollment =>
        {
            var cells = columns.Select(col =>
            {
                if (!periodLookup.TryGetValue((enrollment.Id, col.Year, col.Month), out var period))
                {
                    return new PaymentJournalCellDto(null, col.Year, col.Month, 0, 0, 0, PaymentStatus.Unpaid, "-", false);
                }

                return new PaymentJournalCellDto(
                    period.Id,
                    period.Year,
                    period.Month,
                    period.RequiredAmount,
                    period.PaidAmount,
                    period.RemainingAmount,
                    period.Status,
                    BuildCellDisplay(period),
                    true);
            }).ToList();

            return new PaymentJournalRowDto(
                enrollment.StudentId,
                enrollment.Student.FullName,
                enrollment.Id,
                enrollment.Group.Name,
                cells);
        }).OrderBy(r => r.StudentName).ToList();

        return new PaymentJournalDto(columns, rows);
    }

    public async Task<StudentFinanceSummaryDto?> GetStudentFinanceAsync(Guid studentId, CancellationToken cancellationToken = default)
    {
        EnsureCanViewFinance();
        return await BuildStudentFinanceSummary(studentId, cancellationToken);
    }

    public async Task<StudentFinanceSummaryDto?> GetStudentFinanceHistoryAsync(Guid studentId, CancellationToken cancellationToken = default)
    {
        EnsureCanViewFinance();
        return await BuildStudentFinanceSummary(studentId, cancellationToken);
    }

    public async Task<DebtSummaryDto> GetDebtsAsync(FinanceFilterDto filter, CancellationToken cancellationToken = default)
    {
        EnsureCanViewFinance();
        await RefreshOverdueStatusesAsync(cancellationToken);
        var query = BuildPaymentPeriodQuery(filter).Where(p => p.RemainingAmount > 0);
        var periods = await query.ToListAsync(cancellationToken);

        var items = periods
            .GroupBy(p => new { p.StudentId, p.CourseEnrollmentId })
            .Select(g =>
            {
                var first = g.First();
                var debt = g.Sum(x => x.RemainingAmount);
                var overdueDebt = g.Where(x => x.Status == PaymentStatus.Overdue).Sum(x => x.RemainingAmount);
                var currentDebt = g.Where(x => x.Status != PaymentStatus.Overdue).Sum(x => x.RemainingAmount);
                var worst = g.Any(x => x.Status == PaymentStatus.Overdue) ? PaymentStatus.Overdue :
                    g.Any(x => x.Status == PaymentStatus.PartiallyPaid) ? PaymentStatus.PartiallyPaid : PaymentStatus.Unpaid;

                return new DebtItemDto(
                    first.StudentId,
                    first.Student.FullName,
                    first.CourseEnrollmentId,
                    first.CourseEnrollment.Course.Name,
                    debt,
                    overdueDebt,
                    currentDebt,
                    worst);
            })
            .OrderByDescending(d => d.Debt)
            .ToList();

        return new DebtSummaryDto(
            items.Sum(i => i.Debt),
            items.Count,
            items.Sum(i => i.OverdueDebt),
            items.Sum(i => i.CurrentDebt),
            items);
    }

    public async Task<FinanceReportDto> GetReportsAsync(FinanceFilterDto filter, CancellationToken cancellationToken = default)
    {
        EnsureCanViewFinance();
        var periods = await BuildPaymentPeriodQuery(filter).ToListAsync(cancellationToken);
        var transactions = await ApplyTransactionFilters(
            ApplyCenterScope(_db.Set<PaymentTransaction>().Include(t => t.Student).Include(t => t.CourseEnrollment).ThenInclude(e => e.Course).Include(t => t.PaymentPeriod), filter.Consolidated),
            filter).ToListAsync(cancellationToken);

        return new FinanceReportDto(
            filter.Year ?? DateTime.UtcNow.Year,
            filter.Month,
            periods.Sum(p => p.RequiredAmount),
            periods.Sum(p => p.PaidAmount),
            periods.Sum(p => p.RemainingAmount),
            transactions.Count,
            transactions.Select(MapTransaction).ToList());
    }

    public async Task<FinanceDashboardDto> GetDashboardStatsAsync(int? year, int? month, bool consolidated = false, CancellationToken cancellationToken = default)
    {
        EnsureCanViewFinance();
        await RefreshOverdueStatusesAsync(cancellationToken);
        var now = DateTime.UtcNow;
        var targetYear = year ?? now.Year;
        var targetMonth = month ?? now.Month;

        var currentPeriods = await ApplyCenterScope(_db.Set<PaymentPeriod>(), consolidated)
            .Where(p => p.Year == targetYear && p.Month == targetMonth)
            .ToListAsync(cancellationToken);
        var allPeriods = await ApplyCenterScope(_db.Set<PaymentPeriod>(), consolidated).ToListAsync(cancellationToken);

        var monthlyRevenue = allPeriods
            .GroupBy(p => new { p.Year, p.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new MonthlyChartPointDto(MonthLabel(g.Key.Year, g.Key.Month), g.Sum(x => x.PaidAmount)))
            .ToList();

        var monthlyExpected = allPeriods
            .GroupBy(p => new { p.Year, p.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new MonthlyChartPointDto(MonthLabel(g.Key.Year, g.Key.Month), g.Sum(x => x.RequiredAmount)))
            .ToList();

        var outstandingTrend = allPeriods
            .GroupBy(p => new { p.Year, p.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new MonthlyChartPointDto(MonthLabel(g.Key.Year, g.Key.Month), g.Sum(x => x.RemainingAmount)))
            .ToList();

        var currentStudentIds = currentPeriods.Select(p => p.StudentId).Distinct().ToList();
        var paidStudents = currentPeriods.Count(p => p.Status == PaymentStatus.Paid);
        var partialStudents = currentPeriods.Count(p => p.Status == PaymentStatus.PartiallyPaid);
        var unpaidStudents = currentPeriods.Count(p => p.Status is PaymentStatus.Unpaid or PaymentStatus.Overdue);

        var enrollments = await ApplyCenterScope(_db.Set<CourseEnrollment>(), consolidated).ToListAsync(cancellationToken);
        var newThisMonth = enrollments.Count(e =>
            e.IsNewStudent &&
            e.StartDate.Year == targetYear &&
            e.StartDate.Month == targetMonth);
        var continuingThisMonth = enrollments.Count(e =>
            !e.IsNewStudent &&
            e.StartDate.Year == targetYear &&
            e.StartDate.Month == targetMonth);

        var monthlyNewStudents = enrollments
            .Where(e => e.IsNewStudent)
            .GroupBy(e => new { e.StartDate.Year, e.StartDate.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new MonthlyChartPointDto(MonthLabel(g.Key.Year, g.Key.Month), g.Count()))
            .ToList();

        return new FinanceDashboardDto(
            currentPeriods.Sum(p => p.RequiredAmount),
            currentPeriods.Sum(p => p.PaidAmount),
            allPeriods.Sum(p => p.RemainingAmount),
            allPeriods.Count(p => p.Status == PaymentStatus.Overdue),
            allPeriods.Where(p => p.RemainingAmount > 0).Select(p => p.StudentId).Distinct().Count(),
            monthlyRevenue,
            monthlyExpected,
            outstandingTrend,
            new PaidUnpaidStudentsDto(paidStudents, partialStudents, unpaidStudents),
            newThisMonth,
            continuingThisMonth,
            monthlyNewStudents);
    }

    public async Task GeneratePaymentPeriodsForEnrollmentAsync(Guid enrollmentId, CancellationToken cancellationToken = default)
    {
        await EnsureCanManagePaymentsAsync(cancellationToken);
        var enrollment = await _db.Set<CourseEnrollment>()
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == enrollmentId, cancellationToken)
            ?? throw new InvalidOperationException("Enrollment not found.");

        var cursor = new DateTime(enrollment.StartDate.Year, enrollment.StartDate.Month, 1);
        var end = new DateTime(enrollment.EndDate.Year, enrollment.EndDate.Month, 1);

        while (cursor <= end)
        {
            var exists = await _db.Set<PaymentPeriod>()
                .AnyAsync(p => p.CourseEnrollmentId == enrollmentId && p.Year == cursor.Year && p.Month == cursor.Month, cancellationToken);

            if (!exists)
            {
                var required = enrollment.MonthlyFee;
                _db.Set<PaymentPeriod>().Add(new PaymentPeriod
                {
                    StudentId = enrollment.StudentId,
                    CourseEnrollmentId = enrollmentId,
                    Year = cursor.Year,
                    Month = cursor.Month,
                    RequiredAmount = required,
                    PaidAmount = 0,
                    RemainingAmount = required,
                    Status = PaymentStatus.Unpaid,
                    DueDate = new DateTime(cursor.Year, cursor.Month, 10)
                });
            }

            cursor = cursor.AddMonths(1);
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RefreshOverdueStatusesAsync(CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;
        var overdueCandidates = await _db.Set<PaymentPeriod>()
            .Where(p => p.RemainingAmount > 0 && p.DueDate.Date < today && p.Status != PaymentStatus.Overdue)
            .ToListAsync(cancellationToken);

        if (overdueCandidates.Count == 0) return;

        foreach (var period in overdueCandidates)
        {
            period.Status = PaymentStatus.Overdue;
            period.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<StudentFinanceSummaryDto?> BuildStudentFinanceSummary(Guid studentId, CancellationToken cancellationToken)
    {
        await RefreshOverdueStatusesAsync(cancellationToken);
        var student = await _db.Set<Student>().FirstOrDefaultAsync(s => s.Id == studentId, cancellationToken);
        if (student is null) return null;

        if (_currentUser.Role == UserRole.Owner && _currentUser.ActiveCenterId.HasValue &&
            student.CenterId != _currentUser.ActiveCenterId.Value)
            return null;

        if (_currentUser.Role == UserRole.CenterAdmin && _currentUser.CenterId.HasValue &&
            student.CenterId != _currentUser.CenterId.Value)
            return null;

        var enrollments = await _db.Set<CourseEnrollment>()
            .Include(e => e.Course)
            .Include(e => e.PaymentPeriods)
            .Where(e => e.StudentId == studentId)
            .OrderByDescending(e => e.StartDate)
            .ToListAsync(cancellationToken);

        var enrollmentFinances = enrollments.Select(e =>
        {
            var history = e.PaymentPeriods.OrderBy(p => p.Year).ThenBy(p => p.Month).Select(p =>
            {
                p.Student = student;
                p.CourseEnrollment = e;
                return MapPeriod(p);
            }).ToList();

            return new StudentEnrollmentFinanceDto(
                e.Id,
                e.Course.Name,
                e.MonthlyFee,
                history.Sum(p => p.RequiredAmount),
                history.Sum(p => p.PaidAmount),
                history.Sum(p => p.RemainingAmount),
                history);
        }).ToList();

        return new StudentFinanceSummaryDto(
            student.Id,
            student.FullName,
            enrollmentFinances,
            enrollmentFinances.Sum(e => e.TotalRequired),
            enrollmentFinances.Sum(e => e.TotalPaid),
            enrollmentFinances.Sum(e => e.TotalDebt));
    }

    private IQueryable<PaymentPeriod> PaymentPeriodQuery(bool consolidated = false)
        => ApplyCenterScope(_db.Set<PaymentPeriod>()
            .Include(p => p.Student)
            .Include(p => p.CourseEnrollment).ThenInclude(e => e.Course)
            .Include(p => p.CourseEnrollment).ThenInclude(e => e.Group), consolidated);

    private IQueryable<PaymentPeriod> ApplyCenterScope(IQueryable<PaymentPeriod> query, bool consolidated = false)
    {
        if (_currentUser.Role == UserRole.Owner)
        {
            if (consolidated || !_currentUser.ActiveCenterId.HasValue)
                return query;
            return query.Where(p => p.Student.CenterId == _currentUser.ActiveCenterId.Value);
        }

        if (_currentUser.Role == UserRole.CenterAdmin && _currentUser.CenterId.HasValue)
            return query.Where(p => p.Student.CenterId == _currentUser.CenterId.Value);
        return query;
    }

    private IQueryable<CourseEnrollment> ApplyCenterScope(IQueryable<CourseEnrollment> query, bool consolidated = false)
    {
        if (_currentUser.Role == UserRole.Owner)
        {
            if (consolidated || !_currentUser.ActiveCenterId.HasValue)
                return query;
            return query.Where(e => e.Student.CenterId == _currentUser.ActiveCenterId.Value);
        }

        if (_currentUser.Role == UserRole.CenterAdmin && _currentUser.CenterId.HasValue)
            return query.Where(e => e.Student.CenterId == _currentUser.CenterId.Value);
        return query;
    }

    private IQueryable<PaymentTransaction> ApplyCenterScope(IQueryable<PaymentTransaction> query, bool consolidated = false)
    {
        if (_currentUser.Role == UserRole.Owner)
        {
            if (consolidated || !_currentUser.ActiveCenterId.HasValue)
                return query;
            return query.Where(t => t.Student.CenterId == _currentUser.ActiveCenterId.Value);
        }

        if (_currentUser.Role == UserRole.CenterAdmin && _currentUser.CenterId.HasValue)
            return query.Where(t => t.Student.CenterId == _currentUser.CenterId.Value);
        return query;
    }

    private IQueryable<PaymentPeriod> BuildPaymentPeriodQuery(FinanceFilterDto filter)
    {
        var query = PaymentPeriodQuery(filter.Consolidated);
        if (filter.Year.HasValue) query = query.Where(p => p.Year == filter.Year);
        if (filter.Month.HasValue) query = query.Where(p => p.Month == filter.Month);
        if (filter.CourseId.HasValue) query = query.Where(p => p.CourseEnrollment.CourseId == filter.CourseId);
        if (filter.GroupId.HasValue) query = query.Where(p => p.CourseEnrollment.GroupId == filter.GroupId);
        if (filter.StudentId.HasValue) query = query.Where(p => p.StudentId == filter.StudentId);
        if (filter.TeacherId.HasValue) query = query.Where(p => p.CourseEnrollment.Group.TeacherId == filter.TeacherId);
        if (filter.Status.HasValue) query = query.Where(p => p.Status == filter.Status);
        if (filter.DateFrom.HasValue) query = query.Where(p => p.DueDate >= filter.DateFrom);
        if (filter.DateTo.HasValue) query = query.Where(p => p.DueDate <= filter.DateTo);
        return query;
    }

    private static IQueryable<PaymentTransaction> ApplyTransactionFilters(IQueryable<PaymentTransaction> query, FinanceFilterDto filter)
    {
        if (filter.Year.HasValue) query = query.Where(t => t.PaymentPeriod.Year == filter.Year);
        if (filter.Month.HasValue) query = query.Where(t => t.PaymentPeriod.Month == filter.Month);
        if (filter.CourseId.HasValue) query = query.Where(t => t.CourseEnrollment.CourseId == filter.CourseId);
        if (filter.GroupId.HasValue) query = query.Where(t => t.CourseEnrollment.GroupId == filter.GroupId);
        if (filter.StudentId.HasValue) query = query.Where(t => t.StudentId == filter.StudentId);
        if (filter.TeacherId.HasValue) query = query.Where(t => t.CourseEnrollment.Group.TeacherId == filter.TeacherId);
        if (filter.PaymentMethod.HasValue) query = query.Where(t => t.PaymentMethod == filter.PaymentMethod);
        if (filter.DateFrom.HasValue) query = query.Where(t => t.PaymentDate >= filter.DateFrom);
        if (filter.DateTo.HasValue) query = query.Where(t => t.PaymentDate <= filter.DateTo);
        return query;
    }

    private static void ApplyPeriodTotals(PaymentPeriod period)
    {
        period.RemainingAmount = Math.Max(0, period.RequiredAmount - Math.Min(period.PaidAmount, period.RequiredAmount));
        period.OverpaidAmount = Math.Max(0, period.PaidAmount - period.RequiredAmount);

        if (period.RemainingAmount <= 0)
            period.Status = PaymentStatus.Paid;
        else if (period.PaidAmount > 0)
            period.Status = period.DueDate.Date < DateTime.UtcNow.Date ? PaymentStatus.Overdue : PaymentStatus.PartiallyPaid;
        else
            period.Status = period.DueDate.Date < DateTime.UtcNow.Date ? PaymentStatus.Overdue : PaymentStatus.Unpaid;
    }

    private static PaymentPeriodDto MapPeriod(PaymentPeriod period) => new(
        period.Id,
        period.StudentId,
        period.Student.FullName,
        period.CourseEnrollmentId,
        period.CourseEnrollment.Course.Name,
        period.CourseEnrollment.Group?.Name ?? string.Empty,
        period.Year,
        period.Month,
        MonthLabel(period.Year, period.Month),
        period.RequiredAmount,
        period.PaidAmount,
        period.RemainingAmount,
        period.OverpaidAmount,
        period.Status,
        period.DueDate);

    private static PaymentTransactionDto MapTransaction(PaymentTransaction t) => new(
        t.Id,
        t.StudentId,
        t.Student.FullName,
        t.CourseEnrollmentId,
        t.CourseEnrollment.Course.Name,
        t.PaymentPeriodId,
        t.PaymentPeriod.Year,
        t.PaymentPeriod.Month,
        t.Amount,
        t.PaymentDate,
        t.PaymentMethod,
        t.Note,
        t.CreatedBy,
        t.CreatedAt);

    private static string MonthLabel(int year, int month)
        => new DateTime(year, month, 1).ToString("MMMM yyyy", CultureInfo.InvariantCulture);

    private static string BuildCellDisplay(PaymentPeriod period)
    {
        if (period.Status == PaymentStatus.Paid)
            return $"✓{period.PaidAmount:0}";
        if (period.Status == PaymentStatus.PartiallyPaid)
            return $"{period.PaidAmount:0}/{period.RequiredAmount:0}";
        if (period.Status is PaymentStatus.Unpaid or PaymentStatus.Overdue)
            return $"❌{period.RemainingAmount:0}";
        return "-";
    }

    private static string? AppendNote(string? note, string extra)
        => string.IsNullOrWhiteSpace(note) ? extra : $"{note}; {extra}";

    private void EnsureCanViewFinance()
    {
        if (_currentUser.Role is UserRole.Owner or UserRole.CenterAdmin) return;
        if (_currentUser.Role == UserRole.Teacher &&
            (_currentUser.HasPermission(PermissionKeys.FinanceView) || _currentUser.CanManagePayments))
            return;
        throw new UnauthorizedAccessException("You do not have permission to view finance data.");
    }

    private async Task EnsureCanManagePaymentsAsync(CancellationToken cancellationToken)
    {
        if (_currentUser.Role is UserRole.CenterAdmin or UserRole.Owner) return;

        if (_currentUser.Role != UserRole.Teacher || !_currentUser.TeacherId.HasValue)
            throw new UnauthorizedAccessException("Payment management not allowed.");

        var canManage = await _db.Set<UserAccount>()
            .Where(u => u.TeacherId == _currentUser.TeacherId)
            .Select(u => u.CanManagePayments)
            .FirstOrDefaultAsync(cancellationToken);

        if (!canManage)
            throw new UnauthorizedAccessException("You do not have permission to add payments.");
    }
}
