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

public class SemesterService : ISemesterService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<SemesterService> _logger;

    public SemesterService(AppDbContext context, IMapper mapper, ILogger<SemesterService> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<SemesterResponse>> GetAllAsync(int page, int pageSize, Guid? academicYearId, CancellationToken ct)
    {
        var query = _context.Semesters
            .Include(x => x.AcademicYear)
            .AsQueryable();

        if (academicYearId.HasValue)
        {
            query = query.Where(x => x.AcademicYearId == academicYearId.Value);
        }

        return await PaginationHelper.CreatePagedResultAsync(
            query.OrderByDescending(x => x.CreatedAt),
            page,
            pageSize,
            entity => new SemesterResponse
            {
                Id = entity.Id,
                AcademicYearId = entity.AcademicYearId,
                AcademicYearName = entity.AcademicYear.Name,
                Type = entity.Type,
                TypeName = entity.Type.ToString(),
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                IsActive = entity.IsActive,
                CreatedAt = entity.CreatedAt
            },
            ct);
    }

    public async Task<SemesterResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.Semesters
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity is null) return null;

        return new SemesterResponse
        {
            Id = entity.Id,
            AcademicYearId = entity.AcademicYearId,
            AcademicYearName = entity.AcademicYear.Name,
            Type = entity.Type,
            TypeName = entity.Type.ToString(),
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<SemesterResponse> CreateAsync(CreateSemesterRequest request, CancellationToken ct)
    {
        var academicYear = await _context.AcademicYears.FindAsync([request.AcademicYearId], ct);
        if (academicYear is null)
        {
            throw new NotFoundException($"Tahun akademik dengan ID '{request.AcademicYearId}' tidak ditemukan");
        }

        var exists = await _context.Semesters
            .AnyAsync(x => x.AcademicYearId == request.AcademicYearId && x.Type == request.Type, ct);

        if (exists)
        {
            throw new ConflictException($"Semester {request.Type} untuk tahun akademik '{academicYear.Name}' sudah ada");
        }

        var entity = new Semester
        {
            AcademicYearId = request.AcademicYearId,
            Type = request.Type,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            IsActive = false
        };

        _context.Semesters.Add(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Semester {Type} untuk tahun {Year} berhasil dibuat", entity.Type, academicYear.Name);

        return (await GetByIdAsync(entity.Id, ct))!;
    }

    public async Task<SemesterResponse> UpdateAsync(Guid id, UpdateSemesterRequest request, CancellationToken ct)
    {
        var entity = await _context.Semesters
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity is null)
        {
            throw new NotFoundException($"Semester dengan ID '{id}' tidak ditemukan");
        }

        var duplicateType = await _context.Semesters
            .AnyAsync(x => x.AcademicYearId == entity.AcademicYearId && x.Type == request.Type && x.Id != id, ct);

        if (duplicateType)
        {
            throw new ConflictException($"Semester {request.Type} untuk tahun akademik '{entity.AcademicYear.Name}' sudah ada");
        }

        entity.Type = request.Type;
        entity.StartDate = request.StartDate;
        entity.EndDate = request.EndDate;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Semester berhasil diupdate");

        return (await GetByIdAsync(entity.Id, ct))!;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.Semesters.FindAsync([id], ct);
        if (entity is null)
        {
            throw new NotFoundException($"Semester dengan ID '{id}' tidak ditemukan");
        }

        if (entity.IsActive)
        {
            throw new BadRequestException("Semester yang aktif tidak dapat dihapus");
        }

        _context.Semesters.Remove(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Semester berhasil dihapus");
    }

    public async Task<SemesterResponse> SetActiveAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.Semesters
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity is null)
        {
            throw new NotFoundException($"Semester dengan ID '{id}' tidak ditemukan");
        }

        var currentActive = await _context.Semesters
            .Where(x => x.IsActive && x.Id != id)
            .ToListAsync(ct);

        foreach (var item in currentActive)
        {
            item.IsActive = false;
        }

        entity.IsActive = true;
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Semester {Type} tahun {Year} berhasil diset sebagai semester aktif", entity.Type, entity.AcademicYear.Name);

        return (await GetByIdAsync(entity.Id, ct))!;
    }

    public async Task<SemesterResponse?> GetActiveAsync(CancellationToken ct)
    {
        var entity = await _context.Semesters
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.IsActive, ct);

        return entity is null ? null : new SemesterResponse
        {
            Id = entity.Id,
            AcademicYearId = entity.AcademicYearId,
            AcademicYearName = entity.AcademicYear.Name,
            Type = entity.Type,
            TypeName = entity.Type.ToString(),
            StartDate = entity.StartDate,
            EndDate = entity.EndDate,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt
        };
    }
}
