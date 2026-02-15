using Asp.Versioning;
using BelajarNET.Models.DTOs.Academic;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/active-days")]
[Authorize]
public class ActiveDaysController : ControllerBase
{
    private readonly IActiveDayService _activeDayService;
    private readonly ILogger<ActiveDaysController> _logger;

    public ActiveDaysController(
        IActiveDayService activeDayService,
        ILogger<ActiveDaysController> logger)
    {
        _activeDayService = activeDayService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ActiveDayResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ActiveDayResponse>>>> GetByAcademicYear(
        [FromQuery] Guid academicYearId,
        CancellationToken ct)
    {
        var result = await _activeDayService.GetByAcademicYearAsync(academicYearId, ct);
        return Ok(new ApiResponse<List<ActiveDayResponse>>(true, "Data hari aktif berhasil diambil", result));
    }

    [HttpPut]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<List<ActiveDayResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<ActiveDayResponse>>>> Update(
        [FromBody] UpdateActiveDaysRequest request,
        CancellationToken ct)
    {
        var result = await _activeDayService.UpdateActiveDaysAsync(request, ct);
        return Ok(new ApiResponse<List<ActiveDayResponse>>(true, "Konfigurasi hari aktif berhasil diupdate", result));
    }
}
