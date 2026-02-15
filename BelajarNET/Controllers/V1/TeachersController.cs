using Asp.Versioning;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Teacher;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/teachers")]
[Authorize]
public class TeachersController : ControllerBase
{
    private readonly ITeacherService _teacherService;
    private readonly ILogger<TeachersController> _logger;

    public TeachersController(
        ITeacherService teacherService,
        ILogger<TeachersController> logger)
    {
        _teacherService = teacherService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<TeacherResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<TeacherResponse>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var result = await _teacherService.GetAllAsync(page, pageSize, search, ct);
        return Ok(new ApiResponse<PagedResult<TeacherResponse>>(true, "Data guru berhasil diambil", result));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<TeacherResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<TeacherResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _teacherService.GetByIdAsync(id, ct);
        if (result is null)
        {
            return NotFound(new ApiResponse<TeacherResponse>(false, "Guru tidak ditemukan", null));
        }
        return Ok(new ApiResponse<TeacherResponse>(true, "Data guru berhasil diambil", result));
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<TeacherResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<TeacherResponse>>> Create(
        [FromBody] CreateTeacherRequest request,
        CancellationToken ct)
    {
        var result = await _teacherService.CreateAsync(request, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            new ApiResponse<TeacherResponse>(true, "Guru berhasil dibuat", result));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<TeacherResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<TeacherResponse>>> Update(
        Guid id,
        [FromBody] UpdateTeacherRequest request,
        CancellationToken ct)
    {
        var result = await _teacherService.UpdateAsync(id, request, ct);
        return Ok(new ApiResponse<TeacherResponse>(true, "Guru berhasil diupdate", result));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        await _teacherService.DeleteAsync(id, ct);
        return Ok(new ApiResponse<object>(true, "Guru berhasil dihapus", null));
    }

    [HttpPost("{id:guid}/subjects")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> AssignSubjects(
        Guid id,
        [FromBody] List<Guid> subjectIds,
        CancellationToken ct)
    {
        await _teacherService.AssignSubjectsAsync(new AssignSubjectsRequest
        {
            TeacherId = id,
            SubjectIds = subjectIds
        }, ct);
        return Ok(new ApiResponse<object>(true, "Mata pelajaran berhasil di-assign ke guru", null));
    }

    [HttpGet("{id:guid}/subjects")]
    [ProducesResponseType(typeof(ApiResponse<List<Guid>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<Guid>>>> GetAssignedSubjects(Guid id, CancellationToken ct)
    {
        var result = await _teacherService.GetAssignedSubjectIdsAsync(id, ct);
        return Ok(new ApiResponse<List<Guid>>(true, "Data mata pelajaran guru berhasil diambil", result));
    }
}
