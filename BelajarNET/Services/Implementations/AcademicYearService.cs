using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.DTOs.Academic;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class AcademicYearService : IAcademicYearService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<AcademicYearService> _logger;

    public AcademicYearService(AppDbContext context, IMapper mapper, ILogger<AcademicYearService> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<AcademicYearResponse>> GetAllAsync(int page, int pageSize, string? search, CancellationToken ct)
    {
        var query = _context.AcademicYears.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x => x.Name.Contains(search));
        }

        return await PaginationHelper.CreatePagedResultAsync(
            query.OrderByDescending(x => x.CreatedAt),
            page,
            pageSize,
            _mapper.Map<AcademicYearResponse>,
            ct);
    }

    public async Task<AcademicYearResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.AcademicYears.FindAsync([id], ct);
        return entity is null ? null : _mapper.Map<AcademicYearResponse>(entity);
    }

    public async Task<AcademicYearResponse> CreateAsync(CreateAcademicYearRequest request, CancellationToken ct)
    {
        var exists = await _context.AcademicYears
            .AnyAsync(x => x.Name == request.Name, ct);

        if (exists)
        {
            throw new ConflictException($"Tahun akademik dengan nama '{request.Name}' sudah ada");
        }

        var entity = new AcademicYear
        {
            Name = request.Name,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsActive = false
        };

        _context.AcademicYears.Add(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Tahun akademik {Name} berhasil dibuat", entity.Name);

        return _mapper.Map<AcademicYearResponse>(entity);
    }

    public async Task<AcademicYearResponse> UpdateAsync(Guid id, UpdateAcademicYearRequest request, CancellationToken ct)
    {
        var entity = await _context.AcademicYears.FindAsync([id], ct);
        if (entity is null)
        {
            throw new NotFoundException($"Tahun akademik dengan ID '{id}' tidak ditemukan");
        }

        var duplicateName = await _context.AcademicYears
            .AnyAsync(x => x.Name == request.Name && x.Id != id, ct);

        if (duplicateName)
        {
            throw new ConflictException($"Tahun akademik dengan nama '{request.Name}' sudah ada");
        }

        entity.Name = request.Name;
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Tahun akademik {Name} berhasil diupdate", entity.Name);

        return _mapper.Map<AcademicYearResponse>(entity);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.AcademicYears.FindAsync([id], ct);
        if (entity is null)
        {
            throw new NotFoundException($"Tahun akademik dengan ID '{id}' tidak ditemukan");
        }

        if (entity.IsActive)
        {
            throw new BadRequestException("Tahun akademik yang aktif tidak dapat dihapus");
        }

        _context.AcademicYears.Remove(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Tahun akademik {Name} berhasil dihapus", entity.Name);
    }

    public async Task<AcademicYearResponse> SetActiveAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.AcademicYears.FindAsync([id], ct);
        if (entity is null)
        {
            throw new NotFoundException($"Tahun akademik dengan ID '{id}' tidak ditemukan");
        }

        var currentActive = await _context.AcademicYears
            .Where(x => x.IsActive && x.Id != id)
            .ToListAsync(ct);

        foreach (var item in currentActive)
        {
            item.IsActive = false;
        }

        entity.IsActive = true;
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Tahun akademik {Name} berhasil diset sebagai tahun aktif", entity.Name);

        return _mapper.Map<AcademicYearResponse>(entity);
    }

    public async Task<AcademicYearResponse?> GetActiveAsync(CancellationToken ct)
    {
        var entity = await _context.AcademicYears
            .FirstOrDefaultAsync(x => x.IsActive, ct);

        return entity is null ? null : _mapper.Map<AcademicYearResponse>(entity);
    }
}
