using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.DTOs.Cms;
using BelajarNET.Services.Interfaces;
using Ganss.Xss;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class StaticPageService : IStaticPageService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly HtmlSanitizer _sanitizer;

    public StaticPageService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
        _sanitizer = new HtmlSanitizer();
    }

    public async Task<List<StaticPageResponse>> GetAllAsync(CancellationToken ct)
    {
        var pages = await _context.StaticPages
            .OrderBy(x => x.Slug)
            .ToListAsync(ct);

        return _mapper.Map<List<StaticPageResponse>>(pages);
    }

    public async Task<StaticPageResponse?> GetBySlugAsync(string slug, CancellationToken ct)
    {
        var page = await _context.StaticPages
            .FirstOrDefaultAsync(x => x.Slug == slug, ct);

        return page is null ? null : _mapper.Map<StaticPageResponse>(page);
    }

    public async Task<StaticPageResponse> UpdateAsync(string slug, UpdateStaticPageRequest request, CancellationToken ct)
    {
        var page = await _context.StaticPages
            .FirstOrDefaultAsync(x => x.Slug == slug, ct);

        if (page is null)
            throw new NotFoundException($"StaticPage with slug '{slug}' not found");

        page.Title = request.Title;
        page.Content = _sanitizer.Sanitize(request.Content);

        await _context.SaveChangesAsync(ct);

        return _mapper.Map<StaticPageResponse>(page);
    }
}
