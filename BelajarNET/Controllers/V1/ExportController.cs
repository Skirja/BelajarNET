using Asp.Versioning;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
[Produces("application/json")]
public class ExportController : ControllerBase
{
    private readonly IExportService _exportService;
    private readonly ILogger<ExportController> _logger;

    public ExportController(IExportService exportService, ILogger<ExportController> logger)
    {
        _exportService = exportService;
        _logger = logger;
    }

    /// <summary>
    /// Export rekap absensi siswa ke Excel
    /// </summary>
    /// <param name="classRoomId">Filter by class (optional)</param>
    /// <param name="semesterId">Filter by semester (optional)</param>
    /// <param name="startDate">Start date filter (optional)</param>
    /// <param name="endDate">End date filter (optional)</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Excel file (.xlsx)</returns>
    [HttpGet("attendance")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExportAttendance(
        [FromQuery] Guid? classRoomId,
        [FromQuery] Guid? semesterId,
        [FromQuery] DateOnly? startDate,
        [FromQuery] DateOnly? endDate,
        CancellationToken ct)
    {
        _logger.LogInformation("Export attendance requested by {User}", User.Identity?.Name);

        var excelData = await _exportService.ExportAttendanceToExcelAsync(
            classRoomId, semesterId, startDate, endDate, ct);

        var fileName = $"Rekap_Absensi_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        return File(excelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    /// <summary>
    /// Export rekap nilai per kelas ke Excel
    /// </summary>
    /// <param name="classRoomId">Class ID (required)</param>
    /// <param name="semesterId">Semester ID (required)</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Excel file (.xlsx)</returns>
    [HttpGet("grades/{classRoomId}")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportGrades(
        [FromRoute] Guid classRoomId,
        [FromQuery] Guid semesterId,
        CancellationToken ct)
    {
        _logger.LogInformation("Export grades for ClassRoom {ClassRoomId}, Semester {SemesterId}", classRoomId, semesterId);

        var excelData = await _exportService.ExportGradesToExcelAsync(classRoomId, semesterId, ct);

        var fileName = $"Rekap_Nilai_Kelas_{classRoomId}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        return File(excelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    /// <summary>
    /// Export laporan keuangan bulanan ke Excel
    /// </summary>
    /// <param name="year">Year (required)</param>
    /// <param name="month">Month 1-12 (required)</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Excel file (.xlsx)</returns>
    [HttpGet("finance/monthly")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExportFinanceMonthly(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken ct)
    {
        if (year < 2000 || year > 2100)
            return BadRequest(new { error = "Invalid year. Must be between 2000-2100" });

        if (month < 1 || month > 12)
            return BadRequest(new { error = "Invalid month. Must be between 1-12" });

        _logger.LogInformation("Export finance report for {Year}/{Month}", year, month);

        var excelData = await _exportService.ExportFinanceReportToExcelAsync(year, month, ct);

        var fileName = $"Laporan_Keuangan_{year}{month:00}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        return File(excelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    /// <summary>
    /// Export data siswa ke Excel
    /// </summary>
    /// <param name="classRoomId">Filter by class (optional)</param>
    /// <param name="status">Filter by status (optional)</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Excel file (.xlsx)</returns>
    [HttpGet("students")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportStudents(
        [FromQuery] Guid? classRoomId,
        [FromQuery] StudentStatus? status,
        CancellationToken ct)
    {
        _logger.LogInformation("Export students data requested");

        var excelData = await _exportService.ExportStudentsToExcelAsync(classRoomId, status, ct);

        var fileName = $"Data_Siswa_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        return File(excelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }
}
