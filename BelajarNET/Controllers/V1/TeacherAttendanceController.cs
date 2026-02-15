using Asp.Versioning;
using BelajarNET.Extensions;
using BelajarNET.Models.DTOs.Attendance;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Controllers.V1;

/// <summary>
/// Teacher Attendance Management
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/attendance/teachers")]
[Authorize]
public class TeacherAttendanceController : ControllerBase
{
    private readonly ITeacherAttendanceService _teacherAttendanceService;
    private readonly ILogger<TeacherAttendanceController> _logger;

    public TeacherAttendanceController(
        ITeacherAttendanceService teacherAttendanceService,
        ILogger<TeacherAttendanceController> logger)
    {
        _teacherAttendanceService = teacherAttendanceService;
        _logger = logger;
    }

    /// <summary>
    /// List teacher attendance (Admin only)
    /// </summary>
    [HttpGet]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<TeacherAttendanceResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<TeacherAttendanceResponse>>>> GetAll(
        [FromQuery] Guid? teacherId,
        [FromQuery] DateOnly? startDate,
        [FromQuery] DateOnly? endDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _teacherAttendanceService.GetAllAsync(
            teacherId,
            startDate,
            endDate,
            page,
            pageSize,
            ct);

        return Ok(new ApiResponse<PagedResult<TeacherAttendanceResponse>>(
            true,
            "Data absensi guru berhasil diambil",
            result));
    }

    /// <summary>
    /// Get single teacher attendance record
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Guru)}")]
    [ProducesResponseType(typeof(ApiResponse<TeacherAttendanceResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<TeacherAttendanceResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _teacherAttendanceService.GetByIdAsync(id, ct);
        if (result is null)
            return NotFound(new ApiResponse<TeacherAttendanceResponse>(false, "Data absensi tidak ditemukan", null));

        return Ok(new ApiResponse<TeacherAttendanceResponse>(
            true,
            "Data absensi berhasil diambil",
            result));
    }

    /// <summary>
    /// Teacher check-in dengan photo upload (Guru only - self)
    /// </summary>
    [HttpPost("check-in")]
    [Authorize(Roles = nameof(UserRole.Guru))]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<TeacherAttendanceResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<TeacherAttendanceResponse>>> CheckIn(
        [FromForm] TeacherCheckInRequest request,
        CancellationToken ct)
    {
        var userId = User.GetUserId();
        
        // Get teacherId from userId
        var teacher = await GetTeacherByUserIdAsync(userId, ct);
        if (teacher is null)
            return NotFound(new ApiResponse<TeacherAttendanceResponse>(false, "Data guru tidak ditemukan", null));

        var result = await _teacherAttendanceService.CheckInAsync(teacher.Value, request, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            new ApiResponse<TeacherAttendanceResponse>(true, "Check-in berhasil", result));
    }

    /// <summary>
    /// Teacher check-out (Guru only - self)
    /// </summary>
    [HttpPut("{id:guid}/check-out")]
    [Authorize(Roles = nameof(UserRole.Guru))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<object>>> CheckOut(
        Guid id,
        [FromBody] TeacherCheckOutRequest request,
        CancellationToken ct)
    {
        await _teacherAttendanceService.CheckOutAsync(id, request, ct);

        return Ok(new ApiResponse<object>(true, "Check-out berhasil", null));
    }

    /// <summary>
    /// Get rekap kehadiran guru (Admin only)
    /// </summary>
    [HttpGet("recap")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<TeacherAttendanceRecapResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<TeacherAttendanceRecapResponse>>> GetRecap(
        [FromQuery] Guid teacherId,
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate,
        CancellationToken ct)
    {
        var result = await _teacherAttendanceService.GetRecapAsync(teacherId, startDate, endDate, ct);

        return Ok(new ApiResponse<TeacherAttendanceRecapResponse>(
            true,
            "Rekap kehadiran berhasil diambil",
            result));
    }

    // Helper method to get teacherId from userId
    private async Task<Guid?> GetTeacherByUserIdAsync(Guid userId, CancellationToken ct)
    {
        // This is a simple implementation - in production you might want to inject a service
        var dbContext = HttpContext.RequestServices.GetRequiredService<BelajarNET.Data.AppDbContext>();
        var teacher = await dbContext.Teachers
            .Where(t => t.UserId == userId)
            .FirstOrDefaultAsync(ct);
        
        return teacher?.Id;
    }
}
