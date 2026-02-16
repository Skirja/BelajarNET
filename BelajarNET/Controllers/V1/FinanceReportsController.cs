using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[Route("api/v1/finance-reports")]
public class FinanceReportsController : ControllerBase
{
    private readonly IFinanceReportService _reportService;

    public FinanceReportsController(IFinanceReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("monthly")]
    public async Task<ActionResult<MonthlyRevenueReportResponse>> GetMonthlyReport(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken ct)
    {
        var result = await _reportService.GetMonthlyReportAsync(year, month, ct);
        return Ok(result);
    }

    [HttpGet("yearly")]
    public async Task<ActionResult<YearlyRevenueReportResponse>> GetYearlyReport(
        [FromQuery] int year,
        CancellationToken ct)
    {
        var result = await _reportService.GetYearlyReportAsync(year, ct);
        return Ok(result);
    }

    [HttpGet("outstanding")]
    public async Task<ActionResult<List<OutstandingInvoiceReportResponse>>> GetOutstandingReport(
        [FromQuery] Guid? classRoomId = null,
        CancellationToken ct = default)
    {
        var result = await _reportService.GetOutstandingInvoicesReportAsync(classRoomId, ct);
        return Ok(result);
    }
}
