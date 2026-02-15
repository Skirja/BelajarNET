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
[Route("api/v{version:apiVersion}/settings")]
[Authorize(Roles = nameof(UserRole.Admin))]
public class SettingsController : ControllerBase
{
    private readonly IAppSettingService _appSettingService;
    private readonly ILogger<SettingsController> _logger;

    public SettingsController(
        IAppSettingService appSettingService,
        ILogger<SettingsController> logger)
    {
        _appSettingService = appSettingService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<AppSettingResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<AppSettingResponse>>>> GetAll(CancellationToken ct)
    {
        var result = await _appSettingService.GetAllAsync(ct);
        return Ok(new ApiResponse<List<AppSettingResponse>>(true, "Data pengaturan berhasil diambil", result));
    }

    [HttpGet("{key}")]
    [ProducesResponseType(typeof(ApiResponse<AppSettingResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<AppSettingResponse>>> GetByKey(string key, CancellationToken ct)
    {
        var result = await _appSettingService.GetByKeyAsync(key, ct);
        if (result is null)
        {
            return NotFound(new ApiResponse<AppSettingResponse>(false, "Pengaturan tidak ditemukan", null));
        }
        return Ok(new ApiResponse<AppSettingResponse>(true, "Data pengaturan berhasil diambil", result));
    }

    [HttpPut("{key}")]
    [ProducesResponseType(typeof(ApiResponse<AppSettingResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<AppSettingResponse>>> Update(
        string key,
        [FromBody] UpdateAppSettingRequest request,
        CancellationToken ct)
    {
        var result = await _appSettingService.UpdateAsync(key, request, ct);
        return Ok(new ApiResponse<AppSettingResponse>(true, "Pengaturan berhasil diupdate", result));
    }
}
