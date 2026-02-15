using Asp.Versioning;
using BelajarNET.Extensions;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.User;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Mendapatkan daftar semua user (Admin only)
    /// </summary>
    [HttpGet]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<UserResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<PagedResult<UserResponse>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var result = await _userService.GetAllAsync(page, pageSize, search, ct);

        return Ok(new ApiResponse<PagedResult<UserResponse>>(
            true,
            "Data user berhasil diambil",
            result));
    }

    /// <summary>
    /// Mendapatkan detail user berdasarkan ID (Admin only)
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> GetById(
        Guid id,
        CancellationToken ct)
    {
        var user = await _userService.GetByIdAsync(id, ct);

        return Ok(new ApiResponse<UserResponse>(
            true,
            "Data user berhasil diambil",
            user));
    }

    /// <summary>
    /// Mendapatkan profil user saat ini
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> GetMe(CancellationToken ct)
    {
        var userId = User.GetUserId();
        var user = await _userService.GetCurrentUserAsync(userId, ct);

        return Ok(new ApiResponse<UserResponse>(
            true,
            "Data profil berhasil diambil",
            user));
    }

    /// <summary>
    /// Membuat user baru (Admin only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken ct)
    {
        var user = await _userService.CreateAsync(request, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = user.Id },
            new ApiResponse<UserResponse>(
                true,
                "User berhasil dibuat",
                user));
    }

    /// <summary>
    /// Mengupdate user (Admin only)
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> Update(
        Guid id,
        [FromBody] UpdateUserRequest request,
        CancellationToken ct)
    {
        var user = await _userService.UpdateAsync(id, request, ct);

        return Ok(new ApiResponse<UserResponse>(
            true,
            "User berhasil diupdate",
            user));
    }

    /// <summary>
    /// Menghapus user (soft delete) (Admin only)
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        Guid id,
        CancellationToken ct)
    {
        await _userService.DeleteAsync(id, ct);

        return Ok(new ApiResponse<object>(
            true,
            "User berhasil dihapus",
            null));
    }

    /// <summary>
    /// Mengaktifkan atau menonaktifkan user (Admin only)
    /// </summary>
    [HttpPut("{id:guid}/toggle-active")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> ToggleActive(
        Guid id,
        [FromBody] ToggleUserActiveRequest request,
        CancellationToken ct)
    {
        var user = await _userService.ToggleActiveAsync(id, request.IsActive, ct);

        return Ok(new ApiResponse<UserResponse>(
            true,
            $"User berhasil {(request.IsActive ? "diaktifkan" : "dinonaktifkan")}",
            user));
    }
}
