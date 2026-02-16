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
[Route("api/v{version:apiVersion}/question-bank")]
[Authorize(Roles = "Admin,Guru")]
public class QuestionBankController : ControllerBase
{
    private readonly IQuestionBankService _service;

    public QuestionBankController(IQuestionBankService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<QuestionBankResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? subjectId = null,
        [FromQuery] QuestionType? questionType = null,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var result = await _service.GetAllAsync(page, pageSize, subjectId, questionType, search, ct);
        return Ok(new ApiResponse<PagedResult<QuestionBankResponse>>(true, "Berhasil mengambil data bank soal", result));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<QuestionBankResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        if (result == null)
            return NotFound(new ApiResponse<object>(false, "Soal tidak ditemukan", null));

        return Ok(new ApiResponse<QuestionBankResponse>(true, "Berhasil mengambil data soal", result));
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<QuestionBankResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromForm] CreateQuestionRequest request,
        [FromForm] IFormFile? image,
        CancellationToken ct)
    {
        var userId = User.GetUserId();
        var teacher = await GetTeacherByUserIdAsync(userId, ct);

        var result = await _service.CreateAsync(request, image, teacher.Id, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, new ApiResponse<QuestionBankResponse>(true, "Soal berhasil dibuat", result));
    }

    [HttpPut("{id:guid}")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ApiResponse<QuestionBankResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromForm] UpdateQuestionRequest request,
        [FromForm] IFormFile? image,
        CancellationToken ct)
    {
        var result = await _service.UpdateAsync(id, request, image, ct);
        return Ok(new ApiResponse<QuestionBankResponse>(true, "Soal berhasil diperbarui", result));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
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
