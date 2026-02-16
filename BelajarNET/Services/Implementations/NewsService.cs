using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Cms;
using BelajarNET.Models.Entities;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Ganss.Xss;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class NewsService : INewsService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly FileStorageHelper _fileStorage;
    private readonly HtmlSanitizer _sanitizer;

    public NewsService(AppDbContext context, IMapper mapper, FileStorageHelper fileStorage)
    {
        _context = context;
        _mapper = mapper;
        _fileStorage = fileStorage;
        _sanitizer = new HtmlSanitizer();
    }

    public async Task<PagedResult<NewsResponse>> GetAllAsync(int page, int pageSize, Guid? categoryId, ContentStatus? status, string? search, CancellationToken ct)
    {
        var query = _context.News
            .Include(x => x.Category)
            .Include(x => x.Author)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x => x.Title.Contains(search) || x.Content.Contains(search));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var responses = _mapper.Map<List<NewsResponse>>(items);

        return new PagedResult<NewsResponse>(
            responses,
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)
        );
    }

    public async Task<NewsResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var news = await _context.News
            .Include(x => x.Category)
            .Include(x => x.Author)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return news is null ? null : _mapper.Map<NewsResponse>(news);
    }

    public async Task<NewsResponse?> GetBySlugAsync(string slug, CancellationToken ct)
    {
        var news = await _context.News
            .Include(x => x.Category)
            .Include(x => x.Author)
            .FirstOrDefaultAsync(x => x.Slug == slug, ct);

        return news is null ? null : _mapper.Map<NewsResponse>(news);
    }

    public async Task<NewsResponse> CreateAsync(CreateNewsRequest request, IFormFile? featuredImage, Guid authorUserId, CancellationToken ct)
    {
        // Check category exists
        var categoryExists = await _context.NewsCategories.AnyAsync(x => x.Id == request.CategoryId, ct);
        if (!categoryExists)
            throw new NotFoundException($"NewsCategory with ID {request.CategoryId} not found");

        // Check duplicate slug
        var duplicateSlug = await _context.News.AnyAsync(x => x.Slug == request.Slug, ct);
        if (duplicateSlug)
            throw new ConflictException($"Slug '{request.Slug}' already exists");

        string? imagePath = null;
        if (featuredImage is not null)
        {
            imagePath = await _fileStorage.SaveFileAsync(featuredImage, "cms/news", ct);
        }

        var news = new News
        {
            CategoryId = request.CategoryId,
            Title = request.Title,
            Slug = request.Slug,
            Content = _sanitizer.Sanitize(request.Content),
            FeaturedImagePath = imagePath,
            Status = ContentStatus.Draft,
            AuthorUserId = authorUserId
        };

        _context.News.Add(news);
        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(news.Id, ct))!;
    }

    public async Task<NewsResponse> UpdateAsync(Guid id, UpdateNewsRequest request, IFormFile? featuredImage, CancellationToken ct)
    {
        var news = await _context.News.FindAsync([id], ct);
        if (news is null)
            throw new NotFoundException($"News with ID {id} not found");

        // Check category exists
        var categoryExists = await _context.NewsCategories.AnyAsync(x => x.Id == request.CategoryId, ct);
        if (!categoryExists)
            throw new NotFoundException($"NewsCategory with ID {request.CategoryId} not found");

        // Check duplicate slug
        var duplicateSlug = await _context.News.AnyAsync(x => x.Slug == request.Slug && x.Id != id, ct);
        if (duplicateSlug)
            throw new ConflictException($"Slug '{request.Slug}' already exists");

        if (featuredImage is not null)
        {
            // Delete old image if exists
            if (!string.IsNullOrWhiteSpace(news.FeaturedImagePath))
            {
                _fileStorage.DeleteFile(news.FeaturedImagePath);
            }

            news.FeaturedImagePath = await _fileStorage.SaveFileAsync(featuredImage, "cms/news", ct);
        }

        news.CategoryId = request.CategoryId;
        news.Title = request.Title;
        news.Slug = request.Slug;
        news.Content = _sanitizer.Sanitize(request.Content);

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(id, ct))!;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var news = await _context.News.FindAsync([id], ct);
        if (news is null)
            throw new NotFoundException($"News with ID {id} not found");

        // Delete image if exists
        if (!string.IsNullOrWhiteSpace(news.FeaturedImagePath))
        {
            _fileStorage.DeleteFile(news.FeaturedImagePath);
        }

        _context.News.Remove(news);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<NewsResponse> PublishAsync(Guid id, CancellationToken ct)
    {
        var news = await _context.News.FindAsync([id], ct);
        if (news is null)
            throw new NotFoundException($"News with ID {id} not found");

        news.Status = ContentStatus.Published;
        news.PublishedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(id, ct))!;
    }

    public async Task<NewsResponse> UnpublishAsync(Guid id, CancellationToken ct)
    {
        var news = await _context.News.FindAsync([id], ct);
        if (news is null)
            throw new NotFoundException($"News with ID {id} not found");

        news.Status = ContentStatus.Draft;

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(id, ct))!;
    }
}
