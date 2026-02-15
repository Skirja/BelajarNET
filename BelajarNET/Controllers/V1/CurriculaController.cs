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
[Route("api/v{version:apiVersion}/curricula")]
[Authorize]
public class CurriculaController : ControllerBase
{
    private readonly ICurriculumService _curriculumService;
    private readonly ILogger<CurriculaController> _logger;

    public CurriculaController(
        ICurriculumService curriculumService,
        ILogger<CurriculaController> logger)
    {
        _curriculumService = curriculumService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CurriculumResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<CurriculumResponse>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        CancellationToken ct = default)
    {
        var result = await _curriculumService.GetAllAsync(page, pageSize, search, isActive, ct);
        return Ok(new ApiResponse<PagedResult<CurriculumResponse>>(true, "Data kurikulum berhasil diambil", result));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<CurriculumResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<CurriculumResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _curriculumService.GetByIdAsync(id, ct);
        if (result is null)
        {
            return NotFound(new ApiResponse<CurriculumResponse>(false, "Kurikulum tidak ditemukan", null));
        }
        return Ok(new ApiResponse<CurriculumResponse>(true, "Data kurikulum berhasil diambil", result));
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<CurriculumResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<CurriculumResponse>>> Create(
        [FromBody] CreateCurriculumRequest request,
        CancellationToken ct)
    {
        var result = await _curriculumService.CreateAsync(request, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            new ApiResponse<CurriculumResponse>(true, "Kurikulum berhasil dibuat", result));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<CurriculumResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<CurriculumResponse>>> Update(
        Guid id,
        [FromBody] UpdateCurriculumRequest request,
        CancellationToken ct)
    {
        var result = await _curriculumService.UpdateAsync(id, request, ct);
        return Ok(new ApiResponse<CurriculumResponse>(true, "Kurikulum berhasil diupdate", result));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        await _curriculumService.DeleteAsync(id, ct);
        return Ok(new ApiResponse<object>(true, "Kurikulum berhasil dihapus", null));
    }
}
