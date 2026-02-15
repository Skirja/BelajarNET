using Asp.Versioning;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Extracurricular;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/extracurriculars")]
[Produces("application/json")]
[Authorize]
public class ExtracurricularsController : ControllerBase
{
    private readonly IExtracurricularService _extracurricularService;
    private readonly ILogger<ExtracurricularsController> _logger;

    public ExtracurricularsController(
        IExtracurricularService extracurricularService,
        ILogger<ExtracurricularsController> logger)
    {
        _extracurricularService = extracurricularService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ExtracurricularResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<ExtracurricularResponse>>>> GetAll(
        [FromQuery] Guid? academicYearId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _extracurricularService.GetAllAsync(academicYearId, search, page, pageSize, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ExtracurricularResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ExtracurricularResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _extracurricularService.GetByIdAsync(id, ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<ExtracurricularResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<ExtracurricularResponse>>> Create(
        [FromBody] CreateExtracurricularRequest request,
        CancellationToken ct)
    {
        var result = await _extracurricularService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<ExtracurricularResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ExtracurricularResponse>>> Update(
        Guid id,
        [FromBody] UpdateExtracurricularRequest request,
        CancellationToken ct)
    {
        var result = await _extracurricularService.UpdateAsync(id, request, ct);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        var result = await _extracurricularService.DeleteAsync(id, ct);
        return Ok(result);
    }

    [HttpPost("enroll")]
    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Guru)}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<object>>> Enroll(
        [FromBody] EnrollStudentRequest request,
        CancellationToken ct)
    {
        var result = await _extracurricularService.EnrollStudentAsync(request, ct);
        return Ok(result);
    }

    [HttpPut("grades/{id:guid}")]
    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Guru)}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> UpdateGrade(
        Guid id,
        [FromBody] UpdateExtracurricularGradeRequest request,
        CancellationToken ct)
    {
        var result = await _extracurricularService.UpdateGradeAsync(id, request, ct);
        return Ok(result);
    }
}
