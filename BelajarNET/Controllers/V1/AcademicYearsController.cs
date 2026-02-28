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
[Route("api/v{version:apiVersion}/academic-years")]
[Authorize]
public class AcademicYearsController : ControllerBase
{
    private readonly IAcademicYearService _academicYearService;
    private readonly ILogger<AcademicYearsController> _logger;

    public AcademicYearsController(
        IAcademicYearService academicYearService,
        ILogger<AcademicYearsController> logger)
    {
        _academicYearService = academicYearService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AcademicYearResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<AcademicYearResponse>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var result = await _academicYearService.GetAllAsync(page, pageSize, search, ct);
        return Ok(new ApiResponse<PagedResult<AcademicYearResponse>>(true, "Data tahun akademik berhasil diambil", result));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<AcademicYearResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AcademicYearResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _academicYearService.GetByIdAsync(id, ct);
        if (result is null)
        {
            return NotFound(new ApiResponse<AcademicYearResponse>(false, "Tahun akademik tidak ditemukan", null));
        }
        return Ok(new ApiResponse<AcademicYearResponse>(true, "Data tahun akademik berhasil diambil", result));
    }

    [HttpGet("active")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<AcademicYearResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<AcademicYearResponse>>> GetActive(CancellationToken ct)
    {
        var result = await _academicYearService.GetActiveAsync(ct);
        return Ok(new ApiResponse<AcademicYearResponse>(true, "Data tahun akademik aktif berhasil diambil", result));
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<AcademicYearResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<AcademicYearResponse>>> Create(
        [FromBody] CreateAcademicYearRequest request,
        CancellationToken ct)
    {
        var result = await _academicYearService.CreateAsync(request, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            new ApiResponse<AcademicYearResponse>(true, "Tahun akademik berhasil dibuat", result));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<AcademicYearResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AcademicYearResponse>>> Update(
        Guid id,
        [FromBody] UpdateAcademicYearRequest request,
        CancellationToken ct)
    {
        var result = await _academicYearService.UpdateAsync(id, request, ct);
        return Ok(new ApiResponse<AcademicYearResponse>(true, "Tahun akademik berhasil diupdate", result));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        await _academicYearService.DeleteAsync(id, ct);
        return Ok(new ApiResponse<object>(true, "Tahun akademik berhasil dihapus", null));
    }

    [HttpPut("{id:guid}/set-active")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<AcademicYearResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AcademicYearResponse>>> SetActive(Guid id, CancellationToken ct)
    {
        var result = await _academicYearService.SetActiveAsync(id, ct);
        return Ok(new ApiResponse<AcademicYearResponse>(true, "Tahun akademik berhasil diset sebagai tahun aktif", result));
    }
}
