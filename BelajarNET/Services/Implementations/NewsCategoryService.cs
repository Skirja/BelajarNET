using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Cms;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class NewsCategoryService : INewsCategoryService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public NewsCategoryService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResult<NewsCategoryResponse>> GetAllAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        var query = _context.NewsCategories.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x => x.Name.Contains(search) || x.Slug.Contains(search));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderBy(x => x.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var responses = _mapper.Map<List<NewsCategoryResponse>>(items);

        return new PagedResult<NewsCategoryResponse>(
            responses,
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)
        );
    }

    public async Task<NewsCategoryResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var category = await _context.NewsCategories.FindAsync([id], ct);
        return category is null ? null : _mapper.Map<NewsCategoryResponse>(category);
    }

    public async Task<NewsCategoryResponse> CreateAsync(CreateNewsCategoryRequest request, CancellationToken ct)
    {
        // Check duplicate slug
        var existingSlug = await _context.NewsCategories
            .AnyAsync(x => x.Slug == request.Slug, ct);

        if (existingSlug)
            throw new ConflictException($"Slug '{request.Slug}' already exists");

        var category = new NewsCategory
        {
            Name = request.Name,
            Slug = request.Slug
        };

        _context.NewsCategories.Add(category);
        await _context.SaveChangesAsync(ct);

        return _mapper.Map<NewsCategoryResponse>(category);
    }

    public async Task<NewsCategoryResponse> UpdateAsync(Guid id, UpdateNewsCategoryRequest request, CancellationToken ct)
    {
        var category = await _context.NewsCategories.FindAsync([id], ct);
        if (category is null)
            throw new NotFoundException($"NewsCategory with ID {id} not found");

        // Check duplicate slug (exclude current)
        var duplicateSlug = await _context.NewsCategories
            .AnyAsync(x => x.Slug == request.Slug && x.Id != id, ct);

        if (duplicateSlug)
            throw new ConflictException($"Slug '{request.Slug}' already exists");

        category.Name = request.Name;
        category.Slug = request.Slug;

        await _context.SaveChangesAsync(ct);

        return _mapper.Map<NewsCategoryResponse>(category);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var category = await _context.NewsCategories.FindAsync([id], ct);
        if (category is null)
            throw new NotFoundException($"NewsCategory with ID {id} not found");

        // Check if has news
        var hasNews = await _context.News.AnyAsync(x => x.CategoryId == id, ct);
        if (hasNews)
            throw new ConflictException("Cannot delete category that has news articles");

        _context.NewsCategories.Remove(category);
        await _context.SaveChangesAsync(ct);
    }
}
