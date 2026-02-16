using Asp.Versioning;
using BelajarNET.Extensions;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Elearning;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/forums")]
[Authorize(Roles = "Admin,Guru,Siswa")]
public class ForumsController : ControllerBase
{
    private readonly IForumService _service;

    public ForumsController(IForumService service)
    {
        _service = service;
    }

    [HttpGet("threads")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ForumThreadResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetThreads(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? subjectId = null,
        [FromQuery] Guid? classRoomId = null,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var result = await _service.GetThreadsAsync(page, pageSize, subjectId, classRoomId, search, ct);
        return Ok(new ApiResponse<PagedResult<ForumThreadResponse>>(true, "Berhasil mengambil daftar thread forum", result));
    }

    [HttpGet("threads/{threadId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ForumThreadDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetThreadDetail(Guid threadId, CancellationToken ct)
    {
        var result = await _service.GetThreadDetailAsync(threadId, ct);
        if (result == null)
            return NotFound(new ApiResponse<object>(false, "Thread tidak ditemukan", null));

        return Ok(new ApiResponse<ForumThreadDetailResponse>(true, "Berhasil mengambil detail thread", result));
    }

    [HttpPost("threads")]
    [ProducesResponseType(typeof(ApiResponse<ForumThreadResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateThread([FromBody] CreateForumThreadRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await _service.CreateThreadAsync(request, userId, ct);
        return CreatedAtAction(nameof(GetThreadDetail), new { threadId = result.Id }, new ApiResponse<ForumThreadResponse>(true, "Thread berhasil dibuat", result));
    }

    [HttpPut("threads/{threadId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ForumThreadResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateThread(Guid threadId, [FromBody] UpdateForumThreadRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var isAdmin = User.IsInRole("Admin");

        var result = await _service.UpdateThreadAsync(threadId, request, userId, isAdmin, ct);
        return Ok(new ApiResponse<ForumThreadResponse>(true, "Thread berhasil diperbarui", result));
    }

    [HttpDelete("threads/{threadId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteThread(Guid threadId, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var isAdmin = User.IsInRole("Admin");

        await _service.DeleteThreadAsync(threadId, userId, isAdmin, ct);
        return NoContent();
    }

    [HttpPost("threads/{threadId:guid}/replies")]
    [ProducesResponseType(typeof(ApiResponse<ForumReplyResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateReply(Guid threadId, [FromBody] CreateForumReplyRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var result = await _service.CreateReplyAsync(threadId, request, userId, ct);
        return CreatedAtAction(nameof(GetThreadDetail), new { threadId }, new ApiResponse<ForumReplyResponse>(true, "Balasan berhasil ditambahkan", result));
    }

    [HttpPut("replies/{replyId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ForumReplyResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateReply(Guid replyId, [FromBody] UpdateForumReplyRequest request, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var isAdmin = User.IsInRole("Admin");

        var result = await _service.UpdateReplyAsync(replyId, request, userId, isAdmin, ct);
        return Ok(new ApiResponse<ForumReplyResponse>(true, "Balasan berhasil diperbarui", result));
    }

    [HttpDelete("replies/{replyId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteReply(Guid replyId, CancellationToken ct)
    {
        var userId = User.GetUserId();
        var isAdmin = User.IsInRole("Admin");

        await _service.DeleteReplyAsync(replyId, userId, isAdmin, ct);
        return NoContent();
    }

    [HttpPut("threads/{threadId:guid}/pin")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(typeof(ApiResponse<ForumThreadResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TogglePin(Guid threadId, CancellationToken ct)
    {
        var result = await _service.TogglePinAsync(threadId, ct);
        return Ok(new ApiResponse<ForumThreadResponse>(true, "Status pin thread berhasil diubah", result));
    }

    [HttpPut("threads/{threadId:guid}/lock")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(typeof(ApiResponse<ForumThreadResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ToggleLock(Guid threadId, CancellationToken ct)
    {
        var result = await _service.ToggleLockAsync(threadId, ct);
        return Ok(new ApiResponse<ForumThreadResponse>(true, "Status lock thread berhasil diubah", result));
    }
}
