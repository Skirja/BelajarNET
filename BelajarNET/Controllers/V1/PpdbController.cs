using Asp.Versioning;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Ppdb;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ppdb")]
[Produces("application/json")]
public class PpdbController : ControllerBase
{
    private readonly IPpdbService _ppdbService;
    private readonly IPpdbQuotaService _ppdbQuotaService;
    private readonly ILogger<PpdbController> _logger;

    public PpdbController(
        IPpdbService ppdbService,
        IPpdbQuotaService ppdbQuotaService,
        ILogger<PpdbController> logger)
    {
        _ppdbService = ppdbService;
        _ppdbQuotaService = ppdbQuotaService;
        _logger = logger;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PpdbRegistrationResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<PpdbRegistrationResponse>>> Register(
        [FromForm] RegisterPpdbRequest request,
        [FromForm] List<IFormFile> documents,
        CancellationToken ct)
    {
        var documentList = new List<(string documentType, string filePath, string fileName)>();

        // Save uploaded documents
        if (documents != null && documents.Any())
        {
            var uploadPath = Path.Combine("wwwroot", "uploads", "ppdb-documents");
            Directory.CreateDirectory(uploadPath);

            foreach (var file in documents)
            {
                var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream, ct);
                }

                var relativePath = Path.Combine("uploads", "ppdb-documents", fileName);
                documentList.Add((file.Name, relativePath, file.FileName));
            }
        }

        var result = await _ppdbService.RegisterAsync(request, documentList, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result);
    }

    [HttpGet("status")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PpdbRegistrationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<PpdbRegistrationResponse>>> GetStatus(
        [FromQuery] string regNumber,
        CancellationToken ct)
    {
        var result = await _ppdbService.GetByRegistrationNumberAsync(regNumber, ct);
        return Ok(result);
    }

    [HttpGet("registrations")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PpdbRegistrationResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<PpdbRegistrationResponse>>>> GetAll(
        [FromQuery] Guid? academicYearId,
        [FromQuery] PpdbStatus? status,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _ppdbService.GetAllAsync(academicYearId, status, search, page, pageSize, ct);
        return Ok(result);
    }

    [HttpGet("registrations/{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<PpdbRegistrationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<PpdbRegistrationResponse>>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _ppdbService.GetByIdAsync(id, ct);
        return Ok(result);
    }

    [HttpPut("registrations/{id:guid}/status")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<PpdbRegistrationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<PpdbRegistrationResponse>>> UpdateStatus(
        Guid id,
        [FromBody] UpdatePpdbStatusRequest request,
        CancellationToken ct)
    {
        var result = await _ppdbService.UpdateStatusAsync(id, request, ct);
        return Ok(result);
    }

    [HttpPost("place-student")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<object>>> PlaceStudent(
        [FromBody] PlaceStudentRequest request,
        CancellationToken ct)
    {
        var result = await _ppdbService.PlaceStudentAsync(request, ct);
        return Ok(result);
    }

    [HttpGet("quotas")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<List<PpdbQuotaResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<List<PpdbQuotaResponse>>>> GetQuotas(
        [FromQuery] Guid academicYearId,
        CancellationToken ct)
    {
        var result = await _ppdbQuotaService.GetByAcademicYearAsync(academicYearId, ct);
        return Ok(result);
    }

    [HttpPost("quotas")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<PpdbQuotaResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<PpdbQuotaResponse>>> CreateQuota(
        [FromBody] CreatePpdbQuotaRequest request,
        CancellationToken ct)
    {
        var result = await _ppdbQuotaService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetQuotas), new { academicYearId = request.AcademicYearId }, result);
    }

    [HttpPut("quotas/{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(ApiResponse<PpdbQuotaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<PpdbQuotaResponse>>> UpdateQuota(
        Guid id,
        [FromBody] CreatePpdbQuotaRequest request,
        CancellationToken ct)
    {
        var result = await _ppdbQuotaService.UpdateAsync(id, request, ct);
        return Ok(result);
    }
}
