using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class StudentBillingOverrideService : IStudentBillingOverrideService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public StudentBillingOverrideService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResult<StudentBillingOverrideResponse>> GetAllAsync(
        int page, int pageSize, Guid? studentId, Guid? billingTemplateId, CancellationToken ct)
    {
        var query = _context.StudentBillingOverrides
            .Include(sbo => sbo.Student)
            .Include(sbo => sbo.BillingTemplate)
                .ThenInclude(bt => bt.BillingType)
            .AsQueryable();

        if (studentId.HasValue)
            query = query.Where(sbo => sbo.StudentId == studentId.Value);

        if (billingTemplateId.HasValue)
            query = query.Where(sbo => sbo.BillingTemplateId == billingTemplateId.Value);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(sbo => sbo.Student.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var itemDtos = items.Select(sbo => new StudentBillingOverrideResponse
        {
            Id = sbo.Id,
            StudentId = sbo.StudentId,
            StudentName = sbo.Student.FullName,
            StudentNis = sbo.Student.Nis,
            BillingTemplateId = sbo.BillingTemplateId,
            BillingTypeName = sbo.BillingTemplate.BillingType.Name,
            OriginalAmount = sbo.BillingTemplate.Amount,
            CustomAmount = sbo.CustomAmount,
            Reason = sbo.Reason,
            CreatedAt = sbo.CreatedAt
        }).ToList();

        return new PagedResult<StudentBillingOverrideResponse>(
            itemDtos,
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)
        );
    }

    public async Task<StudentBillingOverrideResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var sbo = await _context.StudentBillingOverrides
            .Include(sbo => sbo.Student)
            .Include(sbo => sbo.BillingTemplate)
                .ThenInclude(bt => bt.BillingType)
            .FirstOrDefaultAsync(sbo => sbo.Id == id, ct);

        if (sbo == null)
            return null;

        return new StudentBillingOverrideResponse
        {
            Id = sbo.Id,
            StudentId = sbo.StudentId,
            StudentName = sbo.Student.FullName,
            StudentNis = sbo.Student.Nis,
            BillingTemplateId = sbo.BillingTemplateId,
            BillingTypeName = sbo.BillingTemplate.BillingType.Name,
            OriginalAmount = sbo.BillingTemplate.Amount,
            CustomAmount = sbo.CustomAmount,
            Reason = sbo.Reason,
            CreatedAt = sbo.CreatedAt
        };
    }

    public async Task<StudentBillingOverrideResponse> CreateAsync(CreateStudentBillingOverrideRequest request, CancellationToken ct)
    {
        var studentExists = await _context.Students.AnyAsync(s => s.Id == request.StudentId, ct);
        if (!studentExists)
            throw new NotFoundException($"Student with ID {request.StudentId} not found");

        var templateExists = await _context.BillingTemplates.AnyAsync(bt => bt.Id == request.BillingTemplateId, ct);
        if (!templateExists)
            throw new NotFoundException($"Billing template with ID {request.BillingTemplateId} not found");

        var exists = await _context.StudentBillingOverrides
            .AnyAsync(sbo => sbo.StudentId == request.StudentId && sbo.BillingTemplateId == request.BillingTemplateId, ct);

        if (exists)
            throw new ConflictException("Override for this student and billing template already exists");

        var sbo = new StudentBillingOverride
        {
            StudentId = request.StudentId,
            BillingTemplateId = request.BillingTemplateId,
            CustomAmount = request.CustomAmount,
            Reason = request.Reason
        };

        _context.StudentBillingOverrides.Add(sbo);
        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(sbo.Id, ct))!;
    }

    public async Task<StudentBillingOverrideResponse> UpdateAsync(Guid id, UpdateStudentBillingOverrideRequest request, CancellationToken ct)
    {
        var sbo = await _context.StudentBillingOverrides
            .FirstOrDefaultAsync(sbo => sbo.Id == id, ct);

        if (sbo == null)
            throw new NotFoundException($"Student billing override with ID {id} not found");

        sbo.CustomAmount = request.CustomAmount;
        sbo.Reason = request.Reason;

        await _context.SaveChangesAsync(ct);

        return (await GetByIdAsync(sbo.Id, ct))!;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var sbo = await _context.StudentBillingOverrides
            .FirstOrDefaultAsync(sbo => sbo.Id == id, ct);

        if (sbo == null)
            throw new NotFoundException($"Student billing override with ID {id} not found");

        sbo.IsDeleted = true;
        sbo.DeletedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
