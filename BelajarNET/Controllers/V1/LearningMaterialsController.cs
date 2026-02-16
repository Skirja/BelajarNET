using Asp.Versioning;
using BelajarNET.Extensions;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Elearning;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/learning-materials")]
[Authorize]
public class LearningMaterialsController : ControllerBase
{
    private readonly ILearningMaterialService _service;

    public LearningMaterialsController(ILearningMaterialService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<LearningMaterialResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? subjectId = null,
        [FromQuery] Guid? classRoomId = null,
        [FromQuery] Guid? semesterId = null,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var result = await _service.GetAllAsync(page, pageSize, subjectId, classRoomId, semesterId, search, ct);
        return Ok(new ApiResponse<PagedResult<LearningMaterialResponse>>(true, "Berhasil mengambil data materi pembelajaran", result));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<LearningMaterialResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        if (result == null)
            return NotFound(new ApiResponse<object>(false, "Materi pembelajaran tidak ditemukan", null));

        return Ok(new ApiResponse<LearningMaterialResponse>(true, "Berhasil mengambil data materi pembelajaran", result));
    }

    [HttpPost]
    [Authorize(Roles = "Guru")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<LearningMaterialResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromForm] CreateLearningMaterialRequest request,
        [FromForm] IFormFile? file,
        CancellationToken ct)
    {
        var userId = User.GetUserId();
        var teacher = await GetTeacherByUserIdAsync(userId, ct);

        var result = await _service.CreateAsync(request, file, teacher.Id, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, new ApiResponse<LearningMaterialResponse>(true, "Materi pembelajaran berhasil dibuat", result));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Guru")]
    [ProducesResponseType(typeof(ApiResponse<LearningMaterialResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateLearningMaterialRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var teacher = await GetTeacherByUserIdAsync(userId, ct);

        var result = await _service.UpdateAsync(id, request, teacher.Id, ct);
        return Ok(new ApiResponse<LearningMaterialResponse>(true, "Materi pembelajaran berhasil diperbarui", result));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var isAdmin = User.IsInRole("Admin");

        Guid teacherId = Guid.Empty;
        if (!isAdmin)
        {
            var teacher = await GetTeacherByUserIdAsync(userId, ct);
            teacherId = teacher.Id;
        }

        await _service.DeleteAsync(id, teacherId, isAdmin, ct);
        return NoContent();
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
