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

public class CurriculumService : ICurriculumService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CurriculumService> _logger;

    public CurriculumService(AppDbContext context, IMapper mapper, ILogger<CurriculumService> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResult<CurriculumResponse>> GetAllAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken ct)
    {
        var query = _context.Curricula.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x => x.Name.Contains(search));
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        return await PaginationHelper.CreatePagedResultAsync(
            query.OrderByDescending(x => x.CreatedAt),
            page,
            pageSize,
            _mapper.Map<CurriculumResponse>,
            ct);
    }

    public async Task<CurriculumResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.Curricula.FindAsync([id], ct);
        return entity is null ? null : _mapper.Map<CurriculumResponse>(entity);
    }

    public async Task<CurriculumResponse> CreateAsync(CreateCurriculumRequest request, CancellationToken ct)
    {
        var exists = await _context.Curricula
            .AnyAsync(x => x.Name == request.Name, ct);

        if (exists)
        {
            throw new ConflictException($"Kurikulum dengan nama '{request.Name}' sudah ada");
        }

        var entity = new Curriculum
        {
            Name = request.Name,
            Description = request.Description,
            IsActive = true
        };

        _context.Curricula.Add(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Kurikulum {Name} berhasil dibuat", entity.Name);

        return _mapper.Map<CurriculumResponse>(entity);
    }

    public async Task<CurriculumResponse> UpdateAsync(Guid id, UpdateCurriculumRequest request, CancellationToken ct)
    {
        var entity = await _context.Curricula.FindAsync([id], ct);
        if (entity is null)
        {
            throw new NotFoundException($"Kurikulum dengan ID '{id}' tidak ditemukan");
        }

        var duplicateName = await _context.Curricula
            .AnyAsync(x => x.Name == request.Name && x.Id != id, ct);

        if (duplicateName)
        {
            throw new ConflictException($"Kurikulum dengan nama '{request.Name}' sudah ada");
        }

        entity.Name = request.Name;
        entity.Description = request.Description;
        entity.IsActive = request.IsActive;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Kurikulum {Name} berhasil diupdate", entity.Name);

        return _mapper.Map<CurriculumResponse>(entity);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.Curricula.FindAsync([id], ct);
        if (entity is null)
        {
            throw new NotFoundException($"Kurikulum dengan ID '{id}' tidak ditemukan");
        }

        var hasSubjects = await _context.Subjects.AnyAsync(x => x.CurriculumId == id, ct);
        if (hasSubjects)
        {
            throw new BadRequestException("Kurikulum tidak dapat dihapus karena masih memiliki mata pelajaran terkait");
        }

        _context.Curricula.Remove(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Kurikulum {Name} berhasil dihapus", entity.Name);
    }
}
