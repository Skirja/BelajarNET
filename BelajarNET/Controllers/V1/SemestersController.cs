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
[Route("api/v{version:apiVersion}/semesters")]
[Authorize]
public class SemestersController : ControllerBase
{
    private readonly ISemesterService _semesterService;
    private readonly ILogger<SemestersController> _logger;

    public SemestersController(
        ISemesterService semesterService,
        ILogger<SemestersController> logger)
    {
        _semesterService = semesterService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<SemesterResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<SemesterResponse>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? academicYearId = null,
        CancellationToken ct = default)
    {
        var result = await _semesterService.GetAllAsync(page, pageSize, academicYearId, ct);
        return Ok(new ApiResponse<PagedResult<SemesterResponse>>(true, "Data semester berhasil diambil", result));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<SemesterResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _semesterService.GetByIdAsync(id, ct);
        if (result is null)
        {
            return NotFound(new ApiResponse<SemesterResponse>(false, "Semester tidak ditemukan", null));
        }
        return Ok(new ApiResponse<SemesterResponse>(true, "Data semester berhasil diambil", result));
    }

    [HttpGet("active")]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<SemesterResponse>>> GetActive(CancellationToken ct)
    {
        var result = await _semesterService.GetActiveAsync(ct);
        return Ok(new ApiResponse<SemesterResponse>(true, "Data semester aktif berhasil diambil", result));
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<SemesterResponse>>> Create(
        [FromBody] CreateSemesterRequest request,
        CancellationToken ct)
    {
        var result = await _semesterService.CreateAsync(request, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            new ApiResponse<SemesterResponse>(true, "Semester berhasil dibuat", result));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<SemesterResponse>>> Update(
        Guid id,
        [FromBody] UpdateSemesterRequest request,
        CancellationToken ct)
    {
        var result = await _semesterService.UpdateAsync(id, request, ct);
        return Ok(new ApiResponse<SemesterResponse>(true, "Semester berhasil diupdate", result));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        await _semesterService.DeleteAsync(id, ct);
        return Ok(new ApiResponse<object>(true, "Semester berhasil dihapus", null));
    }

    [HttpPut("{id:guid}/set-active")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<SemesterResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<SemesterResponse>>> SetActive(Guid id, CancellationToken ct)
    {
        var result = await _semesterService.SetActiveAsync(id, ct);
        return Ok(new ApiResponse<SemesterResponse>(true, "Semester berhasil diset sebagai semester aktif", result));
    }
}
