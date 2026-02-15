using Asp.Versioning;
using BelajarNET.Extensions;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Student;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/students")]
[Produces("application/json")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;
    private readonly ILogger<StudentsController> _logger;

    public StudentsController(IStudentService studentService, ILogger<StudentsController> logger)
    {
        _studentService = studentService;
        _logger = logger;
    }

    [HttpGet]
    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.Guru)}")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<StudentResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<StudentResponse>>>> GetAll(
        [FromQuery] Guid? classRoomId,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _studentService.GetAllAsync(classRoomId, search, page, pageSize, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StudentResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        var currentRole = User.GetUserRole();

        // Admin dan Guru bisa akses semua
        // Siswa hanya bisa akses data sendiri
        // OrangTua bisa akses data anaknya (akan divalidasi di service)

        var result = await _studentService.GetByIdAsync(id, ct);
        return Ok(result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<StudentResponse>>> Update(
        Guid id,
        [FromBody] UpdateStudentRequest request,
        CancellationToken ct)
    {
        var result = await _studentService.UpdateAsync(id, request, ct);
        return Ok(result);
    }

    [HttpPost("assign-class")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<object>>> AssignClass(
        [FromBody] AssignClassRequest request,
        CancellationToken ct)
    {
        var result = await _studentService.AssignClassAsync(request, ct);
        return Ok(result);
    }
}
