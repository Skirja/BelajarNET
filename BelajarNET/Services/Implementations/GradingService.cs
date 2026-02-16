using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Grading;
using BelajarNET.Models.Entities;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BelajarNET.Services.Implementations;

public class GradingService : IGradingService
{
    private readonly AppDbContext _context;
    private readonly ILogger<GradingService> _logger;

    public GradingService(AppDbContext context, ILogger<GradingService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<GradeResponse>> GetAllAsync(
        Guid? studentId,
        Guid? subjectId,
        Guid? gradeComponentId,
        Guid? semesterId,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _context.Grades
            .Include(x => x.Student)
            .Include(x => x.Subject)
            .Include(x => x.GradeComponent)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .AsQueryable();

        if (studentId.HasValue)
            query = query.Where(x => x.StudentId == studentId.Value);

        if (subjectId.HasValue)
            query = query.Where(x => x.SubjectId == subjectId.Value);

        if (gradeComponentId.HasValue)
            query = query.Where(x => x.GradeComponentId == gradeComponentId.Value);

        if (semesterId.HasValue)
            query = query.Where(x => x.SemesterId == semesterId.Value);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(x => x.Student.FullName)
            .ThenBy(x => x.Subject.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new GradeResponse
            {
                Id = x.Id,
                StudentId = x.StudentId,
                StudentName = x.Student.FullName,
                StudentNis = x.Student.Nis,
                SubjectId = x.SubjectId,
                SubjectName = x.Subject.Name,
                GradeComponentId = x.GradeComponentId,
                GradeComponentName = x.GradeComponent.Name,
                SemesterId = x.SemesterId,
                SemesterName = $"{x.Semester.Type} - {x.Semester.AcademicYear.Name}",
                Score = x.Score
            })
            .ToListAsync(ct);

        return new PagedResult<GradeResponse>(
            items,
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)
        );
    }

    public async Task<GradeResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var grade = await _context.Grades
            .Include(x => x.Student)
            .Include(x => x.Subject)
            .Include(x => x.GradeComponent)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (grade == null)
            return null;

        return new GradeResponse
        {
            Id = grade.Id,
            StudentId = grade.StudentId,
            StudentName = grade.Student.FullName,
            StudentNis = grade.Student.Nis,
            SubjectId = grade.SubjectId,
            SubjectName = grade.Subject.Name,
            GradeComponentId = grade.GradeComponentId,
            GradeComponentName = grade.GradeComponent.Name,
            SemesterId = grade.SemesterId,
            SemesterName = $"{grade.Semester.Type} - {grade.Semester.AcademicYear.Name}",
            Score = grade.Score
        };
    }

    public async Task<List<GradeResponse>> BatchCreateOrUpdateAsync(BatchGradeRequest request, CancellationToken ct)
    {
        // Validate grade component exists
        var component = await _context.GradeComponents
            .Include(x => x.Subject)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == request.GradeComponentId, ct);

        if (component == null)
            throw new NotFoundException($"Grade component with ID {request.GradeComponentId} not found");

        // Validate semester exists
        var semester = await _context.Semesters.FindAsync([request.SemesterId], ct);
        if (semester == null)
            throw new NotFoundException($"Semester with ID {request.SemesterId} not found");

        var studentIds = request.Grades.Select(x => x.StudentId).ToList();

        // Validate all students exist
        var existingStudents = await _context.Students
            .Where(x => studentIds.Contains(x.Id))
            .Select(x => new { x.Id, x.FullName, x.Nis })
            .ToListAsync(ct);

        if (existingStudents.Count != studentIds.Count)
        {
            var missingIds = studentIds.Except(existingStudents.Select(x => x.Id));
            throw new NotFoundException($"Students not found: {string.Join(", ", missingIds)}");
        }

        // Get existing grades for these students and component
        var existingGrades = await _context.Grades
            .Where(x => studentIds.Contains(x.StudentId) &&
                       x.GradeComponentId == request.GradeComponentId &&
                       x.SemesterId == request.SemesterId)
            .ToListAsync(ct);

        var responses = new List<GradeResponse>();

        foreach (var gradeItem in request.Grades)
        {
            var existingGrade = existingGrades.FirstOrDefault(x => x.StudentId == gradeItem.StudentId);
            var student = existingStudents.First(x => x.Id == gradeItem.StudentId);

            if (existingGrade != null)
            {
                // Update existing grade
                existingGrade.Score = gradeItem.Score;
                _logger.LogInformation(
                    "Updated grade for Student {StudentId}, Component {ComponentId}, Score: {Score}",
                    gradeItem.StudentId,
                    request.GradeComponentId,
                    gradeItem.Score);
            }
            else
            {
                // Create new grade
                var newGrade = new Grade
                {
                    StudentId = gradeItem.StudentId,
                    SubjectId = component.SubjectId,
                    GradeComponentId = request.GradeComponentId,
                    SemesterId = request.SemesterId,
                    Score = gradeItem.Score
                };

                _context.Grades.Add(newGrade);
                existingGrades.Add(newGrade);

                _logger.LogInformation(
                    "Created grade for Student {StudentId}, Component {ComponentId}, Score: {Score}",
                    gradeItem.StudentId,
                    request.GradeComponentId,
                    gradeItem.Score);
            }

            responses.Add(new GradeResponse
            {
                Id = existingGrade?.Id ?? Guid.Empty,
                StudentId = gradeItem.StudentId,
                StudentName = student.FullName,
                StudentNis = student.Nis,
                SubjectId = component.SubjectId,
                SubjectName = component.Subject.Name,
                GradeComponentId = request.GradeComponentId,
                GradeComponentName = component.Name,
                SemesterId = request.SemesterId,
                SemesterName = $"{component.Semester.Type} - {component.Semester.AcademicYear.Name}",
                Score = gradeItem.Score
            });
        }

        await _context.SaveChangesAsync(ct);

        return responses;
    }

    public async Task<GradeResponse> UpdateAsync(Guid id, UpdateGradeRequest request, CancellationToken ct)
    {
        var grade = await _context.Grades
            .Include(x => x.Student)
            .Include(x => x.Subject)
            .Include(x => x.GradeComponent)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (grade == null)
            throw new NotFoundException($"Grade with ID {id} not found");

        grade.Score = request.Score;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Grade {Id} updated to {Score}", id, request.Score);

        return new GradeResponse
        {
            Id = grade.Id,
            StudentId = grade.StudentId,
            StudentName = grade.Student.FullName,
            StudentNis = grade.Student.Nis,
            SubjectId = grade.SubjectId,
            SubjectName = grade.Subject.Name,
            GradeComponentId = grade.GradeComponentId,
            GradeComponentName = grade.GradeComponent.Name,
            SemesterId = grade.SemesterId,
            SemesterName = $"{grade.Semester.Type} - {grade.Semester.AcademicYear.Name}",
            Score = grade.Score
        };
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var grade = await _context.Grades.FindAsync([id], ct);

        if (grade == null)
            throw new NotFoundException($"Grade with ID {id} not found");

        _context.Grades.Remove(grade);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Grade {Id} deleted", id);
    }

    // Spiritual & Social Grades

    public async Task<PagedResult<SpiritualSocialGradeResponse>> GetSpiritualSocialGradesAsync(
        Guid? studentId,
        Guid? semesterId,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _context.SpiritualSocialGrades
            .Include(x => x.Student)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .AsQueryable();

        if (studentId.HasValue)
            query = query.Where(x => x.StudentId == studentId.Value);

        if (semesterId.HasValue)
            query = query.Where(x => x.SemesterId == semesterId.Value);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(x => x.Student.FullName)
            .ThenBy(x => x.Type)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new SpiritualSocialGradeResponse
            {
                Id = x.Id,
                StudentId = x.StudentId,
                StudentName = x.Student.FullName,
                StudentNis = x.Student.Nis,
                SemesterId = x.SemesterId,
                SemesterName = $"{x.Semester.Type} - {x.Semester.AcademicYear.Name}",
                Type = x.Type,
                TypeName = x.Type == AttitudeType.Spiritual ? "Spiritual" : "Social",
                Grade = x.Grade,
                Description = x.Description
            })
            .ToListAsync(ct);

        return new PagedResult<SpiritualSocialGradeResponse>(
            items,
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)
        );
    }

    public async Task<SpiritualSocialGradeResponse?> GetSpiritualSocialGradeByIdAsync(Guid id, CancellationToken ct)
    {
        var grade = await _context.SpiritualSocialGrades
            .Include(x => x.Student)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (grade == null)
            return null;

        return new SpiritualSocialGradeResponse
        {
            Id = grade.Id,
            StudentId = grade.StudentId,
            StudentName = grade.Student.FullName,
            StudentNis = grade.Student.Nis,
            SemesterId = grade.SemesterId,
            SemesterName = $"{grade.Semester.Type} - {grade.Semester.AcademicYear.Name}",
            Type = grade.Type,
            TypeName = grade.Type == AttitudeType.Spiritual ? "Spiritual" : "Social",
            Grade = grade.Grade,
            Description = grade.Description
        };
    }

    public async Task<SpiritualSocialGradeResponse> CreateSpiritualSocialGradeAsync(
        CreateSpiritualSocialGradeRequest request,
        CancellationToken ct)
    {
        // Validate student exists
        var student = await _context.Students.FindAsync([request.StudentId], ct);
        if (student == null)
            throw new NotFoundException($"Student with ID {request.StudentId} not found");

        // Validate semester exists
        var semester = await _context.Semesters
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == request.SemesterId, ct);
        if (semester == null)
            throw new NotFoundException($"Semester with ID {request.SemesterId} not found");

        // Check if grade already exists for this student, type, and semester
        var existing = await _context.SpiritualSocialGrades
            .FirstOrDefaultAsync(x => x.StudentId == request.StudentId &&
                                     x.Type == request.Type &&
                                     x.SemesterId == request.SemesterId, ct);

        if (existing != null)
            throw new ConflictException($"{request.Type} grade for student {student.FullName} in semester {semester.Type} already exists");

        var grade = new SpiritualSocialGrade
        {
            StudentId = request.StudentId,
            SemesterId = request.SemesterId,
            Type = request.Type,
            Grade = request.Grade.ToUpper(),
            Description = request.Description
        };

        _context.SpiritualSocialGrades.Add(grade);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation(
            "{Type} grade created for Student {StudentId}, Grade: {Grade}",
            request.Type,
            request.StudentId,
            grade.Grade);

        return new SpiritualSocialGradeResponse
        {
            Id = grade.Id,
            StudentId = grade.StudentId,
            StudentName = student.FullName,
            StudentNis = student.Nis,
            SemesterId = grade.SemesterId,
            SemesterName = $"{semester.Type} - {semester.AcademicYear.Name}",
            Type = grade.Type,
            TypeName = grade.Type == AttitudeType.Spiritual ? "Spiritual" : "Social",
            Grade = grade.Grade,
            Description = grade.Description
        };
    }

    public async Task<SpiritualSocialGradeResponse> UpdateSpiritualSocialGradeAsync(
        Guid id,
        UpdateSpiritualSocialGradeRequest request,
        CancellationToken ct)
    {
        var grade = await _context.SpiritualSocialGrades
            .Include(x => x.Student)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (grade == null)
            throw new NotFoundException($"Spiritual/Social grade with ID {id} not found");

        grade.Grade = request.Grade.ToUpper();
        grade.Description = request.Description;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Spiritual/Social grade {Id} updated", id);

        return new SpiritualSocialGradeResponse
        {
            Id = grade.Id,
            StudentId = grade.StudentId,
            StudentName = grade.Student.FullName,
            StudentNis = grade.Student.Nis,
            SemesterId = grade.SemesterId,
            SemesterName = $"{grade.Semester.Type} - {grade.Semester.AcademicYear.Name}",
            Type = grade.Type,
            TypeName = grade.Type == AttitudeType.Spiritual ? "Spiritual" : "Social",
            Grade = grade.Grade,
            Description = grade.Description
        };
    }

    public async Task DeleteSpiritualSocialGradeAsync(Guid id, CancellationToken ct)
    {
        var grade = await _context.SpiritualSocialGrades.FindAsync([id], ct);

        if (grade == null)
            throw new NotFoundException($"Spiritual/Social grade with ID {id} not found");

        _context.SpiritualSocialGrades.Remove(grade);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Spiritual/Social grade {Id} deleted", id);
    }
}
