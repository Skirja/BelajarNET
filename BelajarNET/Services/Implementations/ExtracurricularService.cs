using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Extracurricular;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class ExtracurricularService : IExtracurricularService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ExtracurricularService> _logger;

    public ExtracurricularService(AppDbContext context, ILogger<ExtracurricularService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ApiResponse<PagedResult<ExtracurricularResponse>>> GetAllAsync(
        Guid? academicYearId,
        string? search,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _context.Extracurriculars
            .Include(x => x.AcademicYear)
            .Include(x => x.SupervisorTeacher)
            .AsQueryable();

        if (academicYearId.HasValue)
            query = query.Where(x => x.AcademicYearId == academicYearId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Name.Contains(search));

        query = query.OrderBy(x => x.Name);

        var result = await PaginationHelper.CreatePagedResultAsync(
            query,
            page,
            pageSize,
            MapToResponse,
            ct);

        return new ApiResponse<PagedResult<ExtracurricularResponse>>(true, "Data ekstrakurikuler berhasil diambil", result);
    }

    public async Task<ApiResponse<ExtracurricularResponse>> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var extracurricular = await _context.Extracurriculars
            .Include(x => x.AcademicYear)
            .Include(x => x.SupervisorTeacher)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (extracurricular == null)
            throw new NotFoundException("Ekstrakurikuler tidak ditemukan");

        var response = await MapToResponseWithCountAsync(extracurricular, ct);
        return new ApiResponse<ExtracurricularResponse>(true, "Data ekstrakurikuler ditemukan", response);
    }

    public async Task<ApiResponse<ExtracurricularResponse>> CreateAsync(CreateExtracurricularRequest request, CancellationToken ct)
    {
        var academicYear = await _context.AcademicYears
            .FirstOrDefaultAsync(x => x.Id == request.AcademicYearId, ct);

        if (academicYear == null)
            throw new NotFoundException("Tahun akademik tidak ditemukan");

        if (request.SupervisorTeacherId.HasValue)
        {
            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(x => x.Id == request.SupervisorTeacherId.Value, ct);

            if (teacher == null)
                throw new NotFoundException("Guru pembina tidak ditemukan");
        }

        var extracurricular = new Extracurricular
        {
            Name = request.Name,
            Description = request.Description,
            SupervisorTeacherId = request.SupervisorTeacherId,
            AcademicYearId = request.AcademicYearId
        };

        _context.Extracurriculars.Add(extracurricular);
        await _context.SaveChangesAsync(ct);

        var response = new ExtracurricularResponse
        {
            Id = extracurricular.Id,
            Name = extracurricular.Name,
            Description = extracurricular.Description,
            SupervisorTeacherId = extracurricular.SupervisorTeacherId,
            AcademicYearId = extracurricular.AcademicYearId,
            AcademicYearName = academicYear.Name,
            EnrolledCount = 0
        };

        return new ApiResponse<ExtracurricularResponse>(true, "Ekstrakurikuler berhasil dibuat", response);
    }

    public async Task<ApiResponse<ExtracurricularResponse>> UpdateAsync(Guid id, UpdateExtracurricularRequest request, CancellationToken ct)
    {
        var extracurricular = await _context.Extracurriculars
            .Include(x => x.AcademicYear)
            .Include(x => x.SupervisorTeacher)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (extracurricular == null)
            throw new NotFoundException("Ekstrakurikuler tidak ditemukan");

        if (request.SupervisorTeacherId.HasValue)
        {
            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(x => x.Id == request.SupervisorTeacherId.Value, ct);

            if (teacher == null)
                throw new NotFoundException("Guru pembina tidak ditemukan");
        }

        extracurricular.Name = request.Name;
        extracurricular.Description = request.Description;
        extracurricular.SupervisorTeacherId = request.SupervisorTeacherId;

        await _context.SaveChangesAsync(ct);

        var response = await MapToResponseWithCountAsync(extracurricular, ct);
        return new ApiResponse<ExtracurricularResponse>(true, "Ekstrakurikuler berhasil diupdate", response);
    }

    public async Task<ApiResponse<object>> DeleteAsync(Guid id, CancellationToken ct)
    {
        var extracurricular = await _context.Extracurriculars
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (extracurricular == null)
            throw new NotFoundException("Ekstrakurikuler tidak ditemukan");

        _context.Extracurriculars.Remove(extracurricular);
        await _context.SaveChangesAsync(ct);

        return new ApiResponse<object>(true, "Ekstrakurikuler berhasil dihapus", null);
    }

    public async Task<ApiResponse<object>> EnrollStudentAsync(EnrollStudentRequest request, CancellationToken ct)
    {
        var student = await _context.Students
            .FirstOrDefaultAsync(x => x.Id == request.StudentId, ct);

        if (student == null)
            throw new NotFoundException("Siswa tidak ditemukan");

        var extracurricular = await _context.Extracurriculars
            .FirstOrDefaultAsync(x => x.Id == request.ExtracurricularId, ct);

        if (extracurricular == null)
            throw new NotFoundException("Ekstrakurikuler tidak ditemukan");

        var semester = await _context.Semesters
            .FirstOrDefaultAsync(x => x.Id == request.SemesterId, ct);

        if (semester == null)
            throw new NotFoundException("Semester tidak ditemukan");

        var existing = await _context.StudentExtracurriculars
            .FirstOrDefaultAsync(x =>
                x.StudentId == request.StudentId &&
                x.ExtracurricularId == request.ExtracurricularId &&
                x.SemesterId == request.SemesterId,
                ct);

        if (existing != null)
            throw new ConflictException("Siswa sudah terdaftar di ekstrakurikuler ini");

        var enrollment = new StudentExtracurricular
        {
            StudentId = request.StudentId,
            ExtracurricularId = request.ExtracurricularId,
            SemesterId = request.SemesterId
        };

        _context.StudentExtracurriculars.Add(enrollment);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Student {StudentId} enrolled in extracurricular {ExtracurricularId}", 
            request.StudentId, request.ExtracurricularId);

        return new ApiResponse<object>(true, "Siswa berhasil didaftarkan ke ekstrakurikuler", null);
    }

    public async Task<ApiResponse<object>> UpdateGradeAsync(Guid studentExtracurricularId, UpdateExtracurricularGradeRequest request, CancellationToken ct)
    {
        var enrollment = await _context.StudentExtracurriculars
            .FirstOrDefaultAsync(x => x.Id == studentExtracurricularId, ct);

        if (enrollment == null)
            throw new NotFoundException("Pendaftaran ekstrakurikuler tidak ditemukan");

        enrollment.Grade = request.Grade;
        enrollment.Description = request.Description;

        await _context.SaveChangesAsync(ct);

        return new ApiResponse<object>(true, "Nilai ekstrakurikuler berhasil diupdate", null);
    }

    private ExtracurricularResponse MapToResponse(Extracurricular extracurricular)
    {
        return new ExtracurricularResponse
        {
            Id = extracurricular.Id,
            Name = extracurricular.Name,
            Description = extracurricular.Description,
            SupervisorTeacherId = extracurricular.SupervisorTeacherId,
            SupervisorTeacherName = extracurricular.SupervisorTeacher?.FullName,
            AcademicYearId = extracurricular.AcademicYearId,
            AcademicYearName = extracurricular.AcademicYear?.Name ?? string.Empty,
            EnrolledCount = 0
        };
    }

    private async Task<ExtracurricularResponse> MapToResponseWithCountAsync(Extracurricular extracurricular, CancellationToken ct)
    {
        var enrolledCount = await _context.StudentExtracurriculars
            .CountAsync(x => x.ExtracurricularId == extracurricular.Id, ct);

        var response = MapToResponse(extracurricular);
        return response with { EnrolledCount = enrolledCount };
    }
}
