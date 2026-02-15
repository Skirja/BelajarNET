using Asp.Versioning;
using BelajarNET.Extensions;
using BelajarNET.Models.DTOs.Attendance;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

/// <summary>
/// Student Attendance Management
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/attendance/students")]
[Authorize]
public class AttendanceController : ControllerBase
{
    private readonly IStudentAttendanceService _studentAttendanceService;
    private readonly ILogger<AttendanceController> _logger;

    public AttendanceController(
        IStudentAttendanceService studentAttendanceService,
        ILogger<AttendanceController> logger)
    {
        _studentAttendanceService = studentAttendanceService;
        _logger = logger;
    }

    /// <summary>
    /// List student attendance dengan filter
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Guru)}")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<StudentAttendanceResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<StudentAttendanceResponse>>>> GetAll(
        [FromQuery] Guid? scheduleId,
        [FromQuery] Guid? studentId,
        [FromQuery] Guid? classRoomId,
        [FromQuery] DateOnly? startDate,
        [FromQuery] DateOnly? endDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _studentAttendanceService.GetAllAsync(
            scheduleId,
            studentId,
            classRoomId,
            startDate,
            endDate,
            page,
            pageSize,
            ct);

        return Ok(new ApiResponse<PagedResult<StudentAttendanceResponse>>(
            true,
            "Data absensi siswa berhasil diambil",
            result));
    }

    /// <summary>
    /// Get single attendance record
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Guru)}")]
    [ProducesResponseType(typeof(ApiResponse<StudentAttendanceResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StudentAttendanceResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _studentAttendanceService.GetByIdAsync(id, ct);
        if (result is null)
            return NotFound(new ApiResponse<StudentAttendanceResponse>(false, "Data absensi tidak ditemukan", null));

        return Ok(new ApiResponse<StudentAttendanceResponse>(
            true,
            "Data absensi berhasil diambil",
            result));
    }

    /// <summary>
    /// Batch input attendance per pertemuan (Guru only)
    /// </summary>
    [HttpPost("batch")]
    [Authorize(Roles = nameof(UserRole.Guru))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<object>>> BatchCreate(
        [FromBody] BatchStudentAttendanceRequest request,
        CancellationToken ct)
    {
        var teacherId = User.GetUserId();
        await _studentAttendanceService.BatchCreateAsync(request, teacherId, ct);

        return CreatedAtAction(
            nameof(GetAll),
            new { scheduleId = request.ScheduleId, date = request.Date },
            new ApiResponse<object>(true, "Absensi berhasil disimpan", null));
    }

    /// <summary>
    /// Update single attendance record (Guru only)
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Guru))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Update(
        Guid id,
        [FromBody] UpdateStudentAttendanceRequest request,
        CancellationToken ct)
    {
        await _studentAttendanceService.UpdateAsync(id, request, ct);

        return Ok(new ApiResponse<object>(true, "Absensi berhasil diupdate", null));
    }

    /// <summary>
    /// Get rekap kehadiran siswa per semester
    /// </summary>
    [HttpGet("recap")]
    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Guru)},{nameof(UserRole.OrangTua)}")]
    [ProducesResponseType(typeof(ApiResponse<StudentAttendanceRecapResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StudentAttendanceRecapResponse>>> GetRecap(
        [FromQuery] Guid studentId,
        [FromQuery] Guid semesterId,
        CancellationToken ct)
    {
        var result = await _studentAttendanceService.GetRecapAsync(studentId, semesterId, ct);

        return Ok(new ApiResponse<StudentAttendanceRecapResponse>(
            true,
            "Rekap kehadiran berhasil diambil",
            result));
    }
}
