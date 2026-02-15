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
[Route("api/v{version:apiVersion}/classrooms")]
[Authorize]
public class ClassRoomsController : ControllerBase
{
    private readonly IClassRoomService _classRoomService;
    private readonly ILogger<ClassRoomsController> _logger;

    public ClassRoomsController(
        IClassRoomService classRoomService,
        ILogger<ClassRoomsController> logger)
    {
        _classRoomService = classRoomService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ClassRoomResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<ClassRoomResponse>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? academicYearId = null,
        [FromQuery] int? gradeLevel = null,
        CancellationToken ct = default)
    {
        var result = await _classRoomService.GetAllAsync(page, pageSize, academicYearId, gradeLevel, ct);
        return Ok(new ApiResponse<PagedResult<ClassRoomResponse>>(true, "Data kelas berhasil diambil", result));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ClassRoomResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<ClassRoomResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _classRoomService.GetByIdAsync(id, ct);
        if (result is null)
        {
            return NotFound(new ApiResponse<ClassRoomResponse>(false, "Kelas tidak ditemukan", null));
        }
        return Ok(new ApiResponse<ClassRoomResponse>(true, "Data kelas berhasil diambil", result));
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<ClassRoomResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<ClassRoomResponse>>> Create(
        [FromBody] CreateClassRoomRequest request,
        CancellationToken ct)
    {
        var result = await _classRoomService.CreateAsync(request, ct);
        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            new ApiResponse<ClassRoomResponse>(true, "Kelas berhasil dibuat", result));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<ClassRoomResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<ClassRoomResponse>>> Update(
        Guid id,
        [FromBody] UpdateClassRoomRequest request,
        CancellationToken ct)
    {
        var result = await _classRoomService.UpdateAsync(id, request, ct);
        return Ok(new ApiResponse<ClassRoomResponse>(true, "Kelas berhasil diupdate", result));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        await _classRoomService.DeleteAsync(id, ct);
        return Ok(new ApiResponse<object>(true, "Kelas berhasil dihapus", null));
    }
}
