using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Grading;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BelajarNET.Services.Implementations;

public class GradeComponentService : IGradeComponentService
{
    private readonly AppDbContext _context;
    private readonly ILogger<GradeComponentService> _logger;

    public GradeComponentService(AppDbContext context, ILogger<GradeComponentService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<GradeComponentResponse>> GetAllAsync(
        Guid? subjectId,
        Guid? semesterId,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _context.GradeComponents
            .Include(x => x.Subject)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .AsQueryable();

        if (subjectId.HasValue)
            query = query.Where(x => x.SubjectId == subjectId.Value);

        if (semesterId.HasValue)
            query = query.Where(x => x.SemesterId == semesterId.Value);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(x => x.Subject.Name)
            .ThenBy(x => x.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new GradeComponentResponse
            {
                Id = x.Id,
                SubjectId = x.SubjectId,
                SubjectName = x.Subject.Name,
                SemesterId = x.SemesterId,
                SemesterName = $"{x.Semester.Type} - {x.Semester.AcademicYear.Name}",
                Name = x.Name,
                Weight = x.Weight
            })
            .ToListAsync(ct);

        return new PagedResult<GradeComponentResponse>(
            items,
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)
        );
    }

    public async Task<GradeComponentResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var component = await _context.GradeComponents
            .Include(x => x.Subject)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (component == null)
            return null;

        return new GradeComponentResponse
        {
            Id = component.Id,
            SubjectId = component.SubjectId,
            SubjectName = component.Subject.Name,
            SemesterId = component.SemesterId,
            SemesterName = $"{component.Semester.Type} - {component.Semester.AcademicYear.Name}",
            Name = component.Name,
            Weight = component.Weight
        };
    }

    public async Task<GradeComponentResponse> CreateAsync(CreateGradeComponentRequest request, CancellationToken ct)
    {
        // Validate subject exists
        var subject = await _context.Subjects.FindAsync([request.SubjectId], ct);
        if (subject == null)
            throw new NotFoundException($"Subject with ID {request.SubjectId} not found");

        // Validate semester exists
        var semester = await _context.Semesters
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == request.SemesterId, ct);
        if (semester == null)
            throw new NotFoundException($"Semester with ID {request.SemesterId} not found");

        // Calculate total weight after adding this component
        var currentTotalWeight = await GetTotalWeightAsync(request.SubjectId, request.SemesterId, ct);
        var newTotalWeight = currentTotalWeight + request.Weight;

        if (newTotalWeight > 100)
            throw new ConflictException($"Total weight exceeds 100%. Current: {currentTotalWeight}%, Requested: {request.Weight}%");

        var component = new GradeComponent
        {
            SubjectId = request.SubjectId,
            SemesterId = request.SemesterId,
            Name = request.Name,
            Weight = request.Weight
        };

        _context.GradeComponents.Add(component);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Grade component created: {Name} for Subject {SubjectId}, Weight: {Weight}%",
            component.Name,
            component.SubjectId,
            component.Weight);

        return new GradeComponentResponse
        {
            Id = component.Id,
            SubjectId = component.SubjectId,
            SubjectName = subject.Name,
            SemesterId = component.SemesterId,
            SemesterName = $"{semester.Type} - {semester.AcademicYear.Name}",
            Name = component.Name,
            Weight = component.Weight
        };
    }

    public async Task<GradeComponentResponse> UpdateAsync(Guid id, UpdateGradeComponentRequest request, CancellationToken ct)
    {
        var component = await _context.GradeComponents
            .Include(x => x.Subject)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (component == null)
            throw new NotFoundException($"Grade component with ID {id} not found");

        // Calculate total weight excluding this component
        var otherComponentsWeight = await _context.GradeComponents
            .Where(x => x.SubjectId == component.SubjectId &&
                       x.SemesterId == component.SemesterId &&
                       x.Id != id)
            .SumAsync(x => x.Weight, ct);

        var newTotalWeight = otherComponentsWeight + request.Weight;

        if (newTotalWeight > 100)
            throw new ConflictException($"Total weight exceeds 100%. Other components: {otherComponentsWeight}%, Requested: {request.Weight}%");

        component.Name = request.Name;
        component.Weight = request.Weight;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Grade component {Id} updated", id);

        return new GradeComponentResponse
        {
            Id = component.Id,
            SubjectId = component.SubjectId,
            SubjectName = component.Subject.Name,
            SemesterId = component.SemesterId,
            SemesterName = $"{component.Semester.Type} - {component.Semester.AcademicYear.Name}",
            Name = component.Name,
            Weight = component.Weight
        };
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var component = await _context.GradeComponents
            .Include(x => x.Grades)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (component == null)
            throw new NotFoundException($"Grade component with ID {id} not found");

        // Check if component has grades
        if (component.Grades.Any())
            throw new ConflictException("Cannot delete grade component that has existing grades");

        _context.GradeComponents.Remove(component);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Grade component {Id} deleted", id);
    }

    public async Task<decimal> GetTotalWeightAsync(Guid subjectId, Guid semesterId, CancellationToken ct)
    {
        return await _context.GradeComponents
            .Where(x => x.SubjectId == subjectId && x.SemesterId == semesterId)
            .SumAsync(x => x.Weight, ct);
    }
}
