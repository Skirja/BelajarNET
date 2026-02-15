using Asp.Versioning;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Schedule;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/schedules")]
[Authorize]
public class SchedulesController : ControllerBase
{
    private readonly IScheduleService _scheduleService;
    private readonly ILogger<SchedulesController> _logger;

    public SchedulesController(
        IScheduleService scheduleService,
        ILogger<SchedulesController> logger)
    {
        _scheduleService = scheduleService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ScheduleResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<ScheduleResponse>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? academicYearId = null,
        [FromQuery] Guid? semesterId = null,
        [FromQuery] Guid? classRoomId = null,
        [FromQuery] Guid? teacherId = null,
        [FromQuery] DayOfWeek? dayOfWeek = null,
        CancellationToken ct = default)
    {
        var result = await _scheduleService.GetAllAsync(
            page, pageSize, academicYearId, semesterId, classRoomId, teacherId, dayOfWeek, ct);
        return Ok(new ApiResponse<PagedResult<ScheduleResponse>>(true, "Data jadwal berhasil diambil", result));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ScheduleResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ScheduleResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _scheduleService.GetByIdAsync(id, ct);
        if (result is null)
        {
            return NotFound(new ApiResponse<ScheduleResponse>(false, "Jadwal tidak ditemukan", null));
        }
        return Ok(new ApiResponse<ScheduleResponse>(true, "Data jadwal berhasil diambil", result));
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<ScheduleResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<ScheduleResponse>>> Create(
        [FromBody] CreateScheduleRequest request,
        CancellationToken ct)
    {
        var result = await _scheduleService.CreateAsync(request, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            new ApiResponse<ScheduleResponse>(true, "Jadwal berhasil dibuat", result));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<ScheduleResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ScheduleResponse>>> Update(
        Guid id,
        [FromBody] UpdateScheduleRequest request,
        CancellationToken ct)
    {
        var result = await _scheduleService.UpdateAsync(id, request, ct);
        return Ok(new ApiResponse<ScheduleResponse>(true, "Jadwal berhasil diupdate", result));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        await _scheduleService.DeleteAsync(id, ct);
        return Ok(new ApiResponse<object>(true, "Jadwal berhasil dihapus", null));
    }
}
