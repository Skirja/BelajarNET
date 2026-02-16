using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[Route("api/v1/billing-types")]
public class BillingTypesController : ControllerBase
{
    private readonly IBillingTypeService _billingTypeService;

    public BillingTypesController(IBillingTypeService billingTypeService)
    {
        _billingTypeService = billingTypeService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<BillingTypeResponse>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var result = await _billingTypeService.GetAllAsync(page, pageSize, search, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BillingTypeResponse>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _billingTypeService.GetByIdAsync(id, ct);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<BillingTypeResponse>> Create(
        [FromBody] CreateBillingTypeRequest request,
        CancellationToken ct)
    {
        var result = await _billingTypeService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<BillingTypeResponse>> Update(
        Guid id,
        [FromBody] UpdateBillingTypeRequest request,
        CancellationToken ct)
    {
        var result = await _billingTypeService.UpdateAsync(id, request, ct);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _billingTypeService.DeleteAsync(id, ct);
        return NoContent();
    }
}
