using Asp.Versioning;
using BelajarNET.Extensions;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Elearning;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/exams")]
[Authorize(Roles = "Admin,Guru")]
public class ExamsController : ControllerBase
{
    private readonly IExamService _service;

    public ExamsController(IExamService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ExamResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? teacherId = null,
        [FromQuery] Guid? classRoomId = null,
        [FromQuery] Guid? subjectId = null,
        [FromQuery] bool? isActive = null,
        CancellationToken ct = default)
    {
        var result = await _service.GetAllAsync(page, pageSize, teacherId, classRoomId, subjectId, isActive, ct);
        return Ok(new ApiResponse<PagedResult<ExamResponse>>(true, "Berhasil mengambil data ujian", result));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ExamResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        if (result == null)
            return NotFound(new ApiResponse<object>(false, "Ujian tidak ditemukan", null));

        return Ok(new ApiResponse<ExamResponse>(true, "Berhasil mengambil data ujian", result));
    }

    [HttpGet("{id:guid}/detail")]
    [ProducesResponseType(typeof(ApiResponse<ExamDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDetail(Guid id, CancellationToken ct)
    {
        var result = await _service.GetDetailAsync(id, ct);
        if (result == null)
            return NotFound(new ApiResponse<object>(false, "Ujian tidak ditemukan", null));

        return Ok(new ApiResponse<ExamDetailResponse>(true, "Berhasil mengambil detail ujian", result));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ExamResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateExamRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var teacher = await GetTeacherByUserIdAsync(userId, ct);

        var result = await _service.CreateAsync(request, teacher.Id, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, new ApiResponse<ExamResponse>(true, "Ujian berhasil dibuat", result));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ExamResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateExamRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var teacher = await GetTeacherByUserIdAsync(userId, ct);

        var result = await _service.UpdateAsync(id, request, teacher.Id, ct);
        return Ok(new ApiResponse<ExamResponse>(true, "Ujian berhasil diperbarui", result));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var teacher = await GetTeacherByUserIdAsync(userId, ct);

        await _service.DeleteAsync(id, teacher.Id, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/activate")]
    [ProducesResponseType(typeof(ApiResponse<ExamResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var teacher = await GetTeacherByUserIdAsync(userId, ct);

        var result = await _service.ActivateAsync(id, teacher.Id, ct);
        return Ok(new ApiResponse<ExamResponse>(true, "Ujian berhasil diaktifkan", result));
    }

    [HttpPost("{id:guid}/deactivate")]
    [ProducesResponseType(typeof(ApiResponse<ExamResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var teacher = await GetTeacherByUserIdAsync(userId, ct);

        var result = await _service.DeactivateAsync(id, teacher.Id, ct);
        return Ok(new ApiResponse<ExamResponse>(true, "Ujian berhasil dinonaktifkan", result));
    }

    private async Task<dynamic> GetTeacherByUserIdAsync(Guid userId, CancellationToken ct)
    {
        using var scope = HttpContext.RequestServices.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<Data.AppDbContext>();
        var teacher = await context.Teachers.FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (teacher == null)
            throw new Exceptions.NotFoundException("Data guru tidak ditemukan");
        return teacher;
    }
}
