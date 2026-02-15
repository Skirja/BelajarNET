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
[Route("api/v{version:apiVersion}/parent-students")]
[Produces("application/json")]
[Authorize]
public class ParentStudentsController : ControllerBase
{
    private readonly IParentStudentService _parentStudentService;
    private readonly ILogger<ParentStudentsController> _logger;

    public ParentStudentsController(
        IParentStudentService parentStudentService,
        ILogger<ParentStudentsController> logger)
    {
        _parentStudentService = parentStudentService;
        _logger = logger;
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<object>>> Link(
        [FromBody] LinkParentStudentRequest request,
        CancellationToken ct)
    {
        var result = await _parentStudentService.LinkParentToStudentAsync(request, ct);
        return Ok(result);
    }

    [HttpDelete]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Unlink(
        [FromQuery] Guid parentUserId,
        [FromQuery] Guid studentId,
        CancellationToken ct)
    {
        var result = await _parentStudentService.UnlinkParentFromStudentAsync(parentUserId, studentId, ct);
        return Ok(result);
    }

    [HttpGet("{parentId:guid}/children")]
    [ProducesResponseType(typeof(ApiResponse<List<StudentResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<StudentResponse>>>> GetChildren(
        Guid parentId,
        CancellationToken ct)
    {
        var currentUserId = User.GetUserId();
        var currentRole = User.GetUserRole();

        // Admin bisa akses semua
        // OrangTua hanya bisa akses data anaknya sendiri
        if (currentRole == nameof(UserRole.OrangTua) && currentUserId != parentId)
        {
            return Forbid();
        }

        var result = await _parentStudentService.GetChildrenByParentIdAsync(parentId, ct);
        return Ok(result);
    }
}
