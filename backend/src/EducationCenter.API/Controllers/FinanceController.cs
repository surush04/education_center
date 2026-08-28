using EducationCenter.Application.DTOs.Finance;
using EducationCenter.Application.Interfaces;
using EducationCenter.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EducationCenter.API.Controllers;

[ApiController]
[Route("api/finance")]
[Authorize(Roles = "CenterAdmin,Owner,Teacher")]
public class FinanceController(IFinanceService financeService) : ControllerBase
{
    [HttpGet("payment-periods")]
    public async Task<IActionResult> GetPaymentPeriods([FromQuery] FinanceFilterDto filter, CancellationToken cancellationToken)
        => Ok(await financeService.GetPaymentPeriodsAsync(filter, cancellationToken));

    [HttpGet("payment-periods/{id:guid}")]
    public async Task<IActionResult> GetPaymentPeriod(Guid id, CancellationToken cancellationToken)
    {
        var result = await financeService.GetPaymentPeriodByIdAsync(id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("payment-periods")]
    public async Task<IActionResult> CreatePaymentPeriod([FromBody] CreatePaymentPeriodDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await financeService.CreatePaymentPeriodAsync(dto, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("payment-periods/{id:guid}")]
    public async Task<IActionResult> UpdatePaymentPeriod(Guid id, [FromBody] UpdatePaymentPeriodDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await financeService.UpdatePaymentPeriodAsync(id, dto, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("payment-transactions")]
    public async Task<IActionResult> CreatePaymentTransaction([FromBody] CreatePaymentTransactionDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await financeService.CreatePaymentTransactionAsync(dto, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("payment-transactions")]
    public async Task<IActionResult> GetPaymentTransactions([FromQuery] FinanceFilterDto filter, CancellationToken cancellationToken)
        => Ok(await financeService.GetPaymentTransactionsAsync(filter, cancellationToken));

    [HttpGet("payment-journal")]
    public async Task<IActionResult> GetPaymentJournal([FromQuery] FinanceFilterDto filter, CancellationToken cancellationToken)
        => Ok(await financeService.GetPaymentJournalAsync(filter, cancellationToken));

    [HttpGet("student/{studentId:guid}")]
    public async Task<IActionResult> GetStudentFinance(Guid studentId, CancellationToken cancellationToken)
    {
        var result = await financeService.GetStudentFinanceAsync(studentId, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("student/{studentId:guid}/history")]
    public async Task<IActionResult> GetStudentFinanceHistory(Guid studentId, CancellationToken cancellationToken)
    {
        var result = await financeService.GetStudentFinanceHistoryAsync(studentId, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("debts")]
    public async Task<IActionResult> GetDebts([FromQuery] FinanceFilterDto filter, CancellationToken cancellationToken)
        => Ok(await financeService.GetDebtsAsync(filter, cancellationToken));

    [HttpGet("reports")]
    public async Task<IActionResult> GetReports([FromQuery] FinanceFilterDto filter, CancellationToken cancellationToken)
        => Ok(await financeService.GetReportsAsync(filter, cancellationToken));

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard([FromQuery] int? year, [FromQuery] int? month, [FromQuery] bool consolidated = false, CancellationToken cancellationToken = default)
        => Ok(await financeService.GetDashboardStatsAsync(year, month, consolidated, cancellationToken));

    [HttpPost("enrollments/{enrollmentId:guid}/generate-periods")]
    public async Task<IActionResult> GeneratePeriods(Guid enrollmentId, CancellationToken cancellationToken)
    {
        try
        {
            await financeService.GeneratePaymentPeriodsForEnrollmentAsync(enrollmentId, cancellationToken);
            return Ok(new { message = "Payment periods generated." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
