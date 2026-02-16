using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[Route("api/v1/late-fee-config")]
public class LateFeeConfigController : ControllerBase
{
    private readonly ILateFeeConfigService _lateFeeConfigService;

    public LateFeeConfigController(ILateFeeConfigService lateFeeConfigService)
    {
        _lateFeeConfigService = lateFeeConfigService;
    }

    [HttpGet("{academicYearId:guid}")]
    public async Task<ActionResult<LateFeeConfigResponse>> GetByAcademicYear(Guid academicYearId, CancellationToken ct)
    {
        var result = await _lateFeeConfigService.GetByAcademicYearAsync(academicYearId, ct);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPut]
    public async Task<ActionResult<LateFeeConfigResponse>> CreateOrUpdate(
        [FromBody] LateFeeConfigRequest request,
        CancellationToken ct)
    {
        var result = await _lateFeeConfigService.CreateOrUpdateAsync(request, ct);
        return Ok(result);
    }
}
