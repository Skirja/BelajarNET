using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[Route("api/v1/student-billing-overrides")]
public class StudentBillingOverridesController : ControllerBase
{
    private readonly IStudentBillingOverrideService _overrideService;

    public StudentBillingOverridesController(IStudentBillingOverrideService overrideService)
    {
        _overrideService = overrideService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<StudentBillingOverrideResponse>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? studentId = null,
        [FromQuery] Guid? billingTemplateId = null,
        CancellationToken ct = default)
    {
        var result = await _overrideService.GetAllAsync(page, pageSize, studentId, billingTemplateId, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StudentBillingOverrideResponse>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _overrideService.GetByIdAsync(id, ct);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<StudentBillingOverrideResponse>> Create(
        [FromBody] CreateStudentBillingOverrideRequest request,
        CancellationToken ct)
    {
        var result = await _overrideService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<StudentBillingOverrideResponse>> Update(
        Guid id,
        [FromBody] UpdateStudentBillingOverrideRequest request,
        CancellationToken ct)
    {
        var result = await _overrideService.UpdateAsync(id, request, ct);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _overrideService.DeleteAsync(id, ct);
        return NoContent();
    }
}
