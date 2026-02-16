using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[Route("api/v1/billing-templates")]
public class BillingTemplatesController : ControllerBase
{
    private readonly IBillingTemplateService _billingTemplateService;

    public BillingTemplatesController(IBillingTemplateService billingTemplateService)
    {
        _billingTemplateService = billingTemplateService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<BillingTemplateResponse>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? academicYearId = null,
        [FromQuery] Guid? billingTypeId = null,
        [FromQuery] int? gradeLevel = null,
        CancellationToken ct = default)
    {
        var result = await _billingTemplateService.GetAllAsync(page, pageSize, academicYearId, billingTypeId, gradeLevel, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BillingTemplateResponse>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _billingTemplateService.GetByIdAsync(id, ct);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<BillingTemplateResponse>> Create(
        [FromBody] CreateBillingTemplateRequest request,
        CancellationToken ct)
    {
        var result = await _billingTemplateService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BillingTemplateResponse>> Update(
        Guid id,
        [FromBody] UpdateBillingTemplateRequest request,
        CancellationToken ct)
    {
        var result = await _billingTemplateService.UpdateAsync(id, request, ct);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _billingTemplateService.DeleteAsync(id, ct);
        return NoContent();
    }
}
