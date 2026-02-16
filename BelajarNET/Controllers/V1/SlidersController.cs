using BelajarNET.Models.DTOs.Cms;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[Route("api/v1/sliders")]
[Authorize(Roles = "Admin")]
public class SlidersController : ControllerBase
{
    private readonly ISliderService _service;

    public SlidersController(ISliderService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] bool? isActive = null, CancellationToken ct = default)
    {
        var result = await _service.GetAllAsync(page, pageSize, isActive, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateSliderRequest request, [FromForm] IFormFile image, CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, image, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromForm] UpdateSliderRequest request, [FromForm] IFormFile? image, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(id, request, image, ct);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, ct);
        return NoContent();
    }
}
