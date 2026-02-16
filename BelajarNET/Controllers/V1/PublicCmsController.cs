using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BelajarNET.Controllers.V1;

[ApiController]
[Route("api/v1/public")]
public class PublicCmsController : ControllerBase
{
    private readonly INewsCategoryService _newsCategoryService;
    private readonly INewsService _newsService;
    private readonly ISliderService _sliderService;
    private readonly IAgendaService _agendaService;
    private readonly IStaticPageService _staticPageService;

    public PublicCmsController(
        INewsCategoryService newsCategoryService,
        INewsService newsService,
        ISliderService sliderService,
        IAgendaService agendaService,
        IStaticPageService staticPageService)
    {
        _newsCategoryService = newsCategoryService;
        _newsService = newsService;
        _sliderService = sliderService;
        _agendaService = agendaService;
        _staticPageService = staticPageService;
    }

    [HttpGet("news-categories")]
    public async Task<IActionResult> GetNewsCategories(CancellationToken ct)
    {
        var result = await _newsCategoryService.GetAllAsync(1, 100, null, ct);
        return Ok(result.Items);
    }

    [HttpGet("news")]
    public async Task<IActionResult> GetNews([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] Guid? categoryId = null, CancellationToken ct = default)
    {
        var result = await _newsService.GetAllAsync(page, pageSize, categoryId, ContentStatus.Published, null, ct);
        return Ok(result);
    }

    [HttpGet("news/{slug}")]
    public async Task<IActionResult> GetNewsBySlug(string slug, CancellationToken ct)
    {
        var result = await _newsService.GetBySlugAsync(slug, ct);
        if (result is null || result.Status != ContentStatus.Published)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("sliders")]
    public async Task<IActionResult> GetSliders(CancellationToken ct)
    {
        var result = await _sliderService.GetActiveOrderedAsync(ct);
        return Ok(result);
    }

    [HttpGet("agendas")]
    public async Task<IActionResult> GetAgendas([FromQuery] int limit = 10, CancellationToken ct = default)
    {
        var result = await _agendaService.GetUpcomingPublishedAsync(limit, ct);
        return Ok(result);
    }

    [HttpGet("pages/{slug}")]
    public async Task<IActionResult> GetPageBySlug(string slug, CancellationToken ct)
    {
        var result = await _staticPageService.GetBySlugAsync(slug, ct);
        if (result is null)
            return NotFound();

        return Ok(result);
    }
}
