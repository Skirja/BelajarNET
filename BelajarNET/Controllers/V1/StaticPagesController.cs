using BelajarNET.Models.DTOs.Cms;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[Route("api/v1/pages")]
[Authorize(Roles = "Admin")]
public class StaticPagesController : ControllerBase
{
    private readonly IStaticPageService _service;

    public StaticPagesController(IStaticPageService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await _service.GetAllAsync(ct);
        return Ok(result);
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken ct)
    {
        var result = await _service.GetBySlugAsync(slug, ct);
        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpPut("{slug}")]
    public async Task<IActionResult> Update(string slug, [FromBody] UpdateStaticPageRequest request, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(slug, request, ct);
        return Ok(result);
    }
}
