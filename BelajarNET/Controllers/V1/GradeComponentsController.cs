using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Grading;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[Route("api/v1/grade-components")]
[Authorize]
public class GradeComponentsController : ControllerBase
{
    private readonly IGradeComponentService _service;

    public GradeComponentsController(IGradeComponentService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<GradeComponentResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<GradeComponentResponse>>> GetAll(
        [FromQuery] Guid? subjectId,
        [FromQuery] Guid? semesterId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _service.GetAllAsync(subjectId, semesterId, page, pageSize, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(GradeComponentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GradeComponentResponse>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(typeof(GradeComponentResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GradeComponentResponse>> Create(
        [FromBody] CreateGradeComponentRequest request,
        CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(typeof(GradeComponentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GradeComponentResponse>> Update(
        Guid id,
        [FromBody] UpdateGradeComponentRequest request,
        CancellationToken ct)
    {
        var result = await _service.UpdateAsync(id, request, ct);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("weight-summary")]
    [Authorize(Roles = "Admin,Guru")]
    [ProducesResponseType(typeof(decimal), StatusCodes.Status200OK)]
    public async Task<ActionResult<decimal>> GetTotalWeight(
        [FromQuery] Guid subjectId,
        [FromQuery] Guid semesterId,
        CancellationToken ct)
    {
        var total = await _service.GetTotalWeightAsync(subjectId, semesterId, ct);
        return Ok(new { subjectId, semesterId, totalWeight = total, remaining = 100 - total });
    }
}
