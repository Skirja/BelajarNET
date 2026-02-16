using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Grading;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BelajarNET.Services.Implementations;

public class SubjectKkmService : ISubjectKkmService
{
    private readonly AppDbContext _context;
    private readonly ILogger<SubjectKkmService> _logger;

    public SubjectKkmService(AppDbContext context, ILogger<SubjectKkmService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<SubjectKkmResponse>> GetAllAsync(
        Guid? subjectId,
        Guid? academicYearId,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _context.SubjectKkms
            .Include(x => x.Subject)
            .Include(x => x.AcademicYear)
            .AsQueryable();

        if (subjectId.HasValue)
            query = query.Where(x => x.SubjectId == subjectId.Value);

        if (academicYearId.HasValue)
            query = query.Where(x => x.AcademicYearId == academicYearId.Value);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(x => x.Subject.Name)
            .ThenBy(x => x.AcademicYear.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new SubjectKkmResponse
            {
                Id = x.Id,
                SubjectId = x.SubjectId,
                SubjectName = x.Subject.Name,
                AcademicYearId = x.AcademicYearId,
                AcademicYearName = x.AcademicYear.Name,
                KkmValue = x.KkmValue
            })
            .ToListAsync(ct);

        return new PagedResult<SubjectKkmResponse>(
            items,
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)
        );
    }

    public async Task<SubjectKkmResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var kkm = await _context.SubjectKkms
            .Include(x => x.Subject)
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (kkm == null)
            return null;

        return new SubjectKkmResponse
        {
            Id = kkm.Id,
            SubjectId = kkm.SubjectId,
            SubjectName = kkm.Subject.Name,
            AcademicYearId = kkm.AcademicYearId,
            AcademicYearName = kkm.AcademicYear.Name,
            KkmValue = kkm.KkmValue
        };
    }

    public async Task<decimal?> GetKkmValueAsync(Guid subjectId, Guid academicYearId, CancellationToken ct)
    {
        var kkm = await _context.SubjectKkms
            .FirstOrDefaultAsync(x => x.SubjectId == subjectId && x.AcademicYearId == academicYearId, ct);

        return kkm?.KkmValue;
    }

    public async Task<SubjectKkmResponse> CreateAsync(CreateSubjectKkmRequest request, CancellationToken ct)
    {
        // Validate subject exists
        var subject = await _context.Subjects.FindAsync([request.SubjectId], ct);
        if (subject == null)
            throw new NotFoundException($"Subject with ID {request.SubjectId} not found");

        // Validate academic year exists
        var academicYear = await _context.AcademicYears.FindAsync([request.AcademicYearId], ct);
        if (academicYear == null)
            throw new NotFoundException($"Academic year with ID {request.AcademicYearId} not found");

        // Check if KKM already exists for this subject + academic year
        var existing = await _context.SubjectKkms
            .FirstOrDefaultAsync(x => x.SubjectId == request.SubjectId && x.AcademicYearId == request.AcademicYearId, ct);

        if (existing != null)
            throw new ConflictException($"KKM for subject {subject.Name} in academic year {academicYear.Name} already exists");

        var kkm = new SubjectKkm
        {
            SubjectId = request.SubjectId,
            AcademicYearId = request.AcademicYearId,
            KkmValue = request.KkmValue
        };

        _context.SubjectKkms.Add(kkm);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation(
            "KKM created for Subject {SubjectId}, Academic Year {AcademicYearId}, Value: {KkmValue}",
            kkm.SubjectId,
            kkm.AcademicYearId,
            kkm.KkmValue);

        return new SubjectKkmResponse
        {
            Id = kkm.Id,
            SubjectId = kkm.SubjectId,
            SubjectName = subject.Name,
            AcademicYearId = kkm.AcademicYearId,
            AcademicYearName = academicYear.Name,
            KkmValue = kkm.KkmValue
        };
    }

    public async Task<SubjectKkmResponse> UpdateAsync(Guid id, UpdateSubjectKkmRequest request, CancellationToken ct)
    {
        var kkm = await _context.SubjectKkms
            .Include(x => x.Subject)
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (kkm == null)
            throw new NotFoundException($"KKM with ID {id} not found");

        kkm.KkmValue = request.KkmValue;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("KKM {Id} updated to {KkmValue}", id, kkm.KkmValue);

        return new SubjectKkmResponse
        {
            Id = kkm.Id,
            SubjectId = kkm.SubjectId,
            SubjectName = kkm.Subject.Name,
            AcademicYearId = kkm.AcademicYearId,
            AcademicYearName = kkm.AcademicYear.Name,
            KkmValue = kkm.KkmValue
        };
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var kkm = await _context.SubjectKkms.FindAsync([id], ct);

        if (kkm == null)
            throw new NotFoundException($"KKM with ID {id} not found");

        _context.SubjectKkms.Remove(kkm);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("KKM {Id} deleted", id);
    }
}
