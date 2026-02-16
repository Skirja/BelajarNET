using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class BillingTemplateService : IBillingTemplateService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public BillingTemplateService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResult<BillingTemplateResponse>> GetAllAsync(
        int page, int pageSize, Guid? academicYearId, Guid? billingTypeId, int? gradeLevel, CancellationToken ct)
    {
        var query = _context.BillingTemplates
            .Include(bt => bt.BillingType)
            .Include(bt => bt.AcademicYear)
            .AsQueryable();

        if (academicYearId.HasValue)
            query = query.Where(bt => bt.AcademicYearId == academicYearId.Value);

        if (billingTypeId.HasValue)
            query = query.Where(bt => bt.BillingTypeId == billingTypeId.Value);

        if (gradeLevel.HasValue)
            query = query.Where(bt => bt.GradeLevel == gradeLevel.Value || bt.GradeLevel == null);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(bt => bt.BillingType.Name)
            .ThenBy(bt => bt.GradeLevel)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var itemDtos = items.Select(bt => new BillingTemplateResponse
        {
            Id = bt.Id,
            BillingTypeId = bt.BillingTypeId,
            BillingTypeName = bt.BillingType.Name,
            AcademicYearId = bt.AcademicYearId,
            AcademicYearName = bt.AcademicYear.Name,
            GradeLevel = bt.GradeLevel,
            Amount = bt.Amount,
            DueDay = bt.DueDay,
            CreatedAt = bt.CreatedAt
        }).ToList();

        return new PagedResult<BillingTemplateResponse>(
            itemDtos,
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)
        );
    }

    public async Task<BillingTemplateResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var template = await _context.BillingTemplates
            .Include(bt => bt.BillingType)
            .Include(bt => bt.AcademicYear)
            .FirstOrDefaultAsync(bt => bt.Id == id, ct);

        if (template == null)
            return null;

        return new BillingTemplateResponse
        {
            Id = template.Id,
            BillingTypeId = template.BillingTypeId,
            BillingTypeName = template.BillingType.Name,
            AcademicYearId = template.AcademicYearId,
            AcademicYearName = template.AcademicYear.Name,
            GradeLevel = template.GradeLevel,
            Amount = template.Amount,
            DueDay = template.DueDay,
            CreatedAt = template.CreatedAt
        };
    }

    public async Task<BillingTemplateResponse> CreateAsync(CreateBillingTemplateRequest request, CancellationToken ct)
    {
        var billingTypeExists = await _context.BillingTypes.AnyAsync(bt => bt.Id == request.BillingTypeId, ct);
        if (!billingTypeExists)
            throw new NotFoundException($"Billing type with ID {request.BillingTypeId} not found");

        var academicYearExists = await _context.AcademicYears.AnyAsync(ay => ay.Id == request.AcademicYearId, ct);
        if (!academicYearExists)
            throw new NotFoundException($"Academic year with ID {request.AcademicYearId} not found");

        var exists = await _context.BillingTemplates
            .AnyAsync(bt => bt.BillingTypeId == request.BillingTypeId
                && bt.AcademicYearId == request.AcademicYearId
                && bt.GradeLevel == request.GradeLevel, ct);

        if (exists)
            throw new ConflictException("Billing template for this combination already exists");

        var template = new BillingTemplate
        {
            BillingTypeId = request.BillingTypeId,
            AcademicYearId = request.AcademicYearId,
            GradeLevel = request.GradeLevel,
            Amount = request.Amount,
            DueDay = request.DueDay
        };

        _context.BillingTemplates.Add(template);
        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(template.Id, ct))!;
    }

    public async Task<BillingTemplateResponse> UpdateAsync(Guid id, UpdateBillingTemplateRequest request, CancellationToken ct)
    {
        var template = await _context.BillingTemplates
            .FirstOrDefaultAsync(bt => bt.Id == id, ct);

        if (template == null)
            throw new NotFoundException($"Billing template with ID {id} not found");

        template.Amount = request.Amount;
        template.DueDay = request.DueDay;

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(template.Id, ct))!;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var template = await _context.BillingTemplates
            .FirstOrDefaultAsync(bt => bt.Id == id, ct);

        if (template == null)
            throw new NotFoundException($"Billing template with ID {id} not found");

        template.IsDeleted = true;
        template.DeletedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
