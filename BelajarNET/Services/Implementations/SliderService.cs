using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Cms;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class SliderService : ISliderService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly FileStorageHelper _fileStorage;

    public SliderService(AppDbContext context, IMapper mapper, FileStorageHelper fileStorage)
    {
        _context = context;
        _mapper = mapper;
        _fileStorage = fileStorage;
    }

    public async Task<PagedResult<SliderResponse>> GetAllAsync(int page, int pageSize, bool? isActive, CancellationToken ct)
    {
        var query = _context.Sliders.AsQueryable();

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderBy(x => x.OrderIndex)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var responses = _mapper.Map<List<SliderResponse>>(items);

        return new PagedResult<SliderResponse>(
            responses,
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)
        );
    }

    public async Task<List<SliderResponse>> GetActiveOrderedAsync(CancellationToken ct)
    {
        var sliders = await _context.Sliders
            .Where(x => x.IsActive)
            .OrderBy(x => x.OrderIndex)
            .ToListAsync(ct);

        return _mapper.Map<List<SliderResponse>>(sliders);
    }

    public async Task<SliderResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var slider = await _context.Sliders.FindAsync([id], ct);
        return slider is null ? null : _mapper.Map<SliderResponse>(slider);
    }

    public async Task<SliderResponse> CreateAsync(CreateSliderRequest request, IFormFile image, CancellationToken ct)
    {
        var imagePath = await _fileStorage.SaveFileAsync(image, "cms/sliders", ct);

        var slider = new Slider
        {
            Title = request.Title,
            Subtitle = request.Subtitle,
            ImagePath = imagePath,
            LinkUrl = request.LinkUrl,
            OrderIndex = request.OrderIndex,
            IsActive = request.IsActive
        };

        _context.Sliders.Add(slider);
        await _context.SaveChangesAsync(ct);

        return _mapper.Map<SliderResponse>(slider);
    }

    public async Task<SliderResponse> UpdateAsync(Guid id, UpdateSliderRequest request, IFormFile? image, CancellationToken ct)
    {
        var slider = await _context.Sliders.FindAsync([id], ct);
        if (slider is null)
            throw new NotFoundException($"Slider with ID {id} not found");

        if (image is not null)
        {
            // Delete old image
            _fileStorage.DeleteFile(slider.ImagePath);

            slider.ImagePath = await _fileStorage.SaveFileAsync(image, "cms/sliders", ct);
        }

        slider.Title = request.Title;
        slider.Subtitle = request.Subtitle;
        slider.LinkUrl = request.LinkUrl;
        slider.OrderIndex = request.OrderIndex;
        slider.IsActive = request.IsActive;

        await _context.SaveChangesAsync(ct);

        return _mapper.Map<SliderResponse>(slider);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var slider = await _context.Sliders.FindAsync([id], ct);
        if (slider is null)
            throw new NotFoundException($"Slider with ID {id} not found");

        // Delete image
        _fileStorage.DeleteFile(slider.ImagePath);

        _context.Sliders.Remove(slider);
        await _context.SaveChangesAsync(ct);
    }
}
