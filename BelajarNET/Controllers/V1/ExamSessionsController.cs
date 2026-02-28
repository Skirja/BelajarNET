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
[Route("api/v{version:apiVersion}/exam-sessions")]
[Authorize]
public class ExamSessionsController : ControllerBase
{
    private readonly IExamSessionService _service;

    public ExamSessionsController(IExamSessionService service)
    {
        _service = service;
    }

    [HttpGet("available")]
    [Authorize(Roles = "Siswa")]
    [ProducesResponseType(typeof(ApiResponse<List<ExamResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAvailableExams(CancellationToken ct)
    {
        var userId = User.GetUserId();
        var student = await GetStudentByUserIdAsync(userId, ct);

        var result = await _service.GetAvailableExamsAsync(student.Id, ct);
        return Ok(new ApiResponse<List<ExamResponse>>(true, "Berhasil mengambil ujian yang tersedia", result));
    }

    [HttpPost("{examId:guid}/start")]
    [Authorize(Roles = "Siswa")]
    [ProducesResponseType(typeof(ApiResponse<StartExamResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> StartExam(Guid examId, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var student = await GetStudentByUserIdAsync(userId, ct);

        var result = await _service.StartExamAsync(examId, student.Id, ct);
        return Ok(new ApiResponse<StartExamResponse>(true, "Ujian berhasil dimulai", result));
    }

    [HttpGet("{sessionId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ExamSessionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSession(Guid sessionId, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var isAdmin = User.IsInRole("Admin");

        var result = await _service.GetSessionAsync(sessionId, userId, isAdmin, ct);
        if (result == null)
            return NotFound(new ApiResponse<object>(false, "Sesi ujian tidak ditemukan", null));

        return Ok(new ApiResponse<ExamSessionResponse>(true, "Berhasil mengambil data sesi ujian", result));
    }

    [HttpPut("{sessionId:guid}/answer")]
    [Authorize(Roles = "Siswa")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SaveAnswer(
        Guid sessionId,
        [FromBody] SubmitAnswerRequest request,
        CancellationToken ct)
    {
        var userId = User.GetUserId();
        var student = await GetStudentByUserIdAsync(userId, ct);

        await _service.SaveAnswerAsync(sessionId, request, student.Id, ct);
        return NoContent();
    }

    [HttpPost("{sessionId:guid}/submit")]
    [Authorize(Roles = "Siswa")]
    [ProducesResponseType(typeof(ApiResponse<ExamSessionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SubmitExam(Guid sessionId, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var student = await GetStudentByUserIdAsync(userId, ct);

        var result = await _service.SubmitExamAsync(sessionId, student.Id, ct);
        return Ok(new ApiResponse<ExamSessionResponse>(true, "Ujian berhasil dikumpulkan", result));
    }

    [HttpPut("{sessionId:guid}/grade-essay")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GradeEssay(
        Guid sessionId,
        [FromBody] GradeEssayRequest request,
        CancellationToken ct)
    {
        var userId = User.GetUserId();
        var teacher = await GetTeacherByUserIdAsync(userId, ct);

        await _service.GradeEssayAsync(sessionId, request, teacher.Id, ct);
        return NoContent();
    }

    [HttpGet("by-exam/{examId:guid}")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(typeof(ApiResponse<ExamSubmissionsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSubmissionsByExamId(Guid examId, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var isAdmin = User.IsInRole("Admin");

        Guid teacherId = Guid.Empty;
        if (!isAdmin)
        {
            var teacher = await GetTeacherByUserIdAsync(userId, ct);
            teacherId = teacher.Id;
        }

        var result = await _service.GetSubmissionsByExamIdAsync(examId, teacherId, isAdmin, ct);
        return Ok(new ApiResponse<ExamSubmissionsResponse>(true, "Berhasil mengambil data submissions", result));
    }

    private async Task<dynamic> GetStudentByUserIdAsync(Guid userId, CancellationToken ct)
    {
        using var scope = HttpContext.RequestServices.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<Data.AppDbContext>();
        var student = await context.Students.FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (student == null)
            throw new Exceptions.NotFoundException("Data siswa tidak ditemukan");
        return student;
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
