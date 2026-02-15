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
[Route("api/v{version:apiVersion}/subjects")]
[Authorize]
public class SubjectsController : ControllerBase
{
    private readonly ISubjectService _subjectService;
    private readonly ILogger<SubjectsController> _logger;

    public SubjectsController(
        ISubjectService subjectService,
        ILogger<SubjectsController> logger)
    {
        _subjectService = subjectService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<SubjectResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<SubjectResponse>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] Guid? curriculumId = null,
        CancellationToken ct = default)
    {
        var result = await _subjectService.GetAllAsync(page, pageSize, search, curriculumId, ct);
        return Ok(new ApiResponse<PagedResult<SubjectResponse>>(true, "Data mata pelajaran berhasil diambil", result));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<SubjectResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _subjectService.GetByIdAsync(id, ct);
        if (result is null)
        {
            return NotFound(new ApiResponse<SubjectResponse>(false, "Mata pelajaran tidak ditemukan", null));
        }
        return Ok(new ApiResponse<SubjectResponse>(true, "Data mata pelajaran berhasil diambil", result));
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<SubjectResponse>>> Create(
        [FromBody] CreateSubjectRequest request,
        CancellationToken ct)
    {
        var result = await _subjectService.CreateAsync(request, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            new ApiResponse<SubjectResponse>(true, "Mata pelajaran berhasil dibuat", result));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<SubjectResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<SubjectResponse>>> Update(
        Guid id,
        [FromBody] UpdateSubjectRequest request,
        CancellationToken ct)
    {
        var result = await _subjectService.UpdateAsync(id, request, ct);
        return Ok(new ApiResponse<SubjectResponse>(true, "Mata pelajaran berhasil diupdate", result));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        await _subjectService.DeleteAsync(id, ct);
        return Ok(new ApiResponse<object>(true, "Mata pelajaran berhasil dihapus", null));
    }
}
