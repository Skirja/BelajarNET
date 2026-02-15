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

public class SubjectService : ISubjectService
{
    private readonly AppDbContext _context;
    private readonly ILogger<SubjectService> _logger;

    public SubjectService(AppDbContext context, ILogger<SubjectService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<SubjectResponse>> GetAllAsync(int page, int pageSize, string? search, Guid? curriculumId, CancellationToken ct)
    {
        var query = _context.Subjects
            .Include(x => x.Curriculum)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x => x.Name.Contains(search) || x.Code.Contains(search));
        }

        if (curriculumId.HasValue)
        {
            query = query.Where(x => x.CurriculumId == curriculumId.Value);
        }

        return await PaginationHelper.CreatePagedResultAsync(
            query.OrderBy(x => x.Code),
            page,
            pageSize,
            entity => new SubjectResponse
            {
                Id = entity.Id,
                Code = entity.Code,
                Name = entity.Name,
                CurriculumId = entity.CurriculumId,
                CurriculumName = entity.Curriculum.Name,
                Description = entity.Description,
                CreatedAt = entity.CreatedAt
            },
            ct);
    }

    public async Task<SubjectResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.Subjects
            .Include(x => x.Curriculum)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity is null) return null;

        return new SubjectResponse
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            CurriculumId = entity.CurriculumId,
            CurriculumName = entity.Curriculum.Name,
            Description = entity.Description,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<SubjectResponse> CreateAsync(CreateSubjectRequest request, CancellationToken ct)
    {
        var curriculum = await _context.Curricula.FindAsync([request.CurriculumId], ct);
        if (curriculum is null)
        {
            throw new NotFoundException($"Kurikulum dengan ID '{request.CurriculumId}' tidak ditemukan");
        }

        var codeExists = await _context.Subjects
            .AnyAsync(x => x.Code == request.Code, ct);

        if (codeExists)
        {
            throw new ConflictException($"Kode mata pelajaran '{request.Code}' sudah ada");
        }

        var entity = new Subject
        {
            Code = request.Code,
            Name = request.Name,
            CurriculumId = request.CurriculumId,
            Description = request.Description
        };

        _context.Subjects.Add(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Mata pelajaran {Name} ({Code}) berhasil dibuat", entity.Name, entity.Code);

        return (await GetByIdAsync(entity.Id, ct))!;
    }

    public async Task<SubjectResponse> UpdateAsync(Guid id, UpdateSubjectRequest request, CancellationToken ct)
    {
        var entity = await _context.Subjects.FindAsync([id], ct);
        if (entity is null)
        {
            throw new NotFoundException($"Mata pelajaran dengan ID '{id}' tidak ditemukan");
        }

        var curriculum = await _context.Curricula.FindAsync([request.CurriculumId], ct);
        if (curriculum is null)
        {
            throw new NotFoundException($"Kurikulum dengan ID '{request.CurriculumId}' tidak ditemukan");
        }

        var duplicateCode = await _context.Subjects
            .AnyAsync(x => x.Code == request.Code && x.Id != id, ct);

        if (duplicateCode)
        {
            throw new ConflictException($"Kode mata pelajaran '{request.Code}' sudah ada");
        }

        entity.Code = request.Code;
        entity.Name = request.Name;
        entity.CurriculumId = request.CurriculumId;
        entity.Description = request.Description;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Mata pelajaran {Name} ({Code}) berhasil diupdate", entity.Name, entity.Code);

        return (await GetByIdAsync(entity.Id, ct))!;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.Subjects.FindAsync([id], ct);
        if (entity is null)
        {
            throw new NotFoundException($"Mata pelajaran dengan ID '{id}' tidak ditemukan");
        }

        _context.Subjects.Remove(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Mata pelajaran {Name} ({Code}) berhasil dihapus", entity.Name, entity.Code);
    }
}
