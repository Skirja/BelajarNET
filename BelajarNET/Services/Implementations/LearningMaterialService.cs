using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Elearning;
using BelajarNET.Models.Entities;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class LearningMaterialService : ILearningMaterialService
{
    private readonly AppDbContext _context;
    private readonly ILogger<LearningMaterialService> _logger;
    private readonly FileStorageHelper _fileStorage;

    public LearningMaterialService(AppDbContext context, ILogger<LearningMaterialService> logger, FileStorageHelper fileStorage)
    {
        _context = context;
        _logger = logger;
        _fileStorage = fileStorage;
    }

    public async Task<PagedResult<LearningMaterialResponse>> GetAllAsync(
        int page,
        int pageSize,
        Guid? subjectId,
        Guid? classRoomId,
        Guid? semesterId,
        string? search,
        CancellationToken ct)
    {
        var query = _context.LearningMaterials
            .Include(x => x.Subject)
            .Include(x => x.Teacher)
            .Include(x => x.ClassRoom)
            .Include(x => x.Semester)
            .AsQueryable();

        if (subjectId.HasValue)
            query = query.Where(x => x.SubjectId == subjectId.Value);

        if (classRoomId.HasValue)
            query = query.Where(x => x.ClassRoomId == classRoomId.Value);

        if (semesterId.HasValue)
            query = query.Where(x => x.SemesterId == semesterId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Title.Contains(search) || (x.Description != null && x.Description.Contains(search)));

        query = query.OrderByDescending(x => x.CreatedAt);

        return await PaginationHelper.CreatePagedResultAsync(
            query,
            page,
            pageSize,
            entity => new LearningMaterialResponse
            {
                Id = entity.Id,
                SubjectId = entity.SubjectId,
                SubjectName = entity.Subject.Name,
                TeacherId = entity.TeacherId,
                TeacherName = entity.Teacher.FullName,
                ClassRoomId = entity.ClassRoomId,
                ClassRoomName = entity.ClassRoom.Name,
                SemesterId = entity.SemesterId,
                SemesterName = $"{entity.Semester.Type} - {entity.Semester.AcademicYear.Name}",
                Title = entity.Title,
                Description = entity.Description,
                MaterialType = entity.MaterialType,
                FilePath = entity.FilePath,
                FileName = entity.FileName,
                ExternalUrl = entity.ExternalUrl,
                CreatedAt = entity.CreatedAt
            },
            ct);
    }

    public async Task<LearningMaterialResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.LearningMaterials
            .Include(x => x.Subject)
            .Include(x => x.Teacher)
            .Include(x => x.ClassRoom)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity == null)
            return null;

        return new LearningMaterialResponse
        {
            Id = entity.Id,
            SubjectId = entity.SubjectId,
            SubjectName = entity.Subject.Name,
            TeacherId = entity.TeacherId,
            TeacherName = entity.Teacher.FullName,
            ClassRoomId = entity.ClassRoomId,
            ClassRoomName = entity.ClassRoom.Name,
            SemesterId = entity.SemesterId,
            SemesterName = $"{entity.Semester.Type} - {entity.Semester.AcademicYear.Name}",
            Title = entity.Title,
            Description = entity.Description,
            MaterialType = entity.MaterialType,
            FilePath = entity.FilePath,
            FileName = entity.FileName,
            ExternalUrl = entity.ExternalUrl,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<LearningMaterialResponse> CreateAsync(
        CreateLearningMaterialRequest request,
        IFormFile? file,
        Guid teacherId,
        CancellationToken ct)
    {
        var subject = await _context.Subjects.FindAsync([request.SubjectId], ct);
        if (subject == null)
            throw new NotFoundException("Mata pelajaran tidak ditemukan");

        var classRoom = await _context.ClassRooms.FindAsync([request.ClassRoomId], ct);
        if (classRoom == null)
            throw new NotFoundException("Kelas tidak ditemukan");

        var semester = await _context.Semesters
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == request.SemesterId, ct);
        if (semester == null)
            throw new NotFoundException("Semester tidak ditemukan");

        var entity = new LearningMaterial
        {
            SubjectId = request.SubjectId,
            TeacherId = teacherId,
            ClassRoomId = request.ClassRoomId,
            SemesterId = request.SemesterId,
            Title = request.Title,
            Description = request.Description,
            MaterialType = request.MaterialType,
            ExternalUrl = request.ExternalUrl
        };

        if (request.MaterialType == MaterialType.File && file != null)
        {
            var relativePath = await _fileStorage.SaveFileAsync(
                file,
                "learning-materials",
                ct);

            entity.FilePath = relativePath;
            entity.FileName = file.FileName;
        }

        _context.LearningMaterials.Add(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Learning material {Title} created by teacher {TeacherId}", entity.Title, teacherId);

        return new LearningMaterialResponse
        {
            Id = entity.Id,
            SubjectId = entity.SubjectId,
            SubjectName = subject.Name,
            TeacherId = entity.TeacherId,
            TeacherName = string.Empty,
            ClassRoomId = entity.ClassRoomId,
            ClassRoomName = classRoom.Name,
            SemesterId = entity.SemesterId,
            SemesterName = $"{semester.Type} - {semester.AcademicYear.Name}",
            Title = entity.Title,
            Description = entity.Description,
            MaterialType = entity.MaterialType,
            FilePath = entity.FilePath,
            FileName = entity.FileName,
            ExternalUrl = entity.ExternalUrl,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<LearningMaterialResponse> UpdateAsync(
        Guid id,
        UpdateLearningMaterialRequest request,
        Guid teacherId,
        CancellationToken ct)
    {
        var entity = await _context.LearningMaterials
            .Include(x => x.Subject)
            .Include(x => x.ClassRoom)
            .Include(x => x.Semester)
                .ThenInclude(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity == null)
            throw new NotFoundException("Materi pembelajaran tidak ditemukan");

        if (entity.TeacherId != teacherId)
            throw new ForbiddenException("Anda tidak memiliki akses untuk mengubah materi ini");

        entity.Title = request.Title;
        entity.Description = request.Description;
        entity.ExternalUrl = request.ExternalUrl;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Learning material {Id} updated by teacher {TeacherId}", id, teacherId);

        return new LearningMaterialResponse
        {
            Id = entity.Id,
            SubjectId = entity.SubjectId,
            SubjectName = entity.Subject.Name,
            TeacherId = entity.TeacherId,
            TeacherName = string.Empty,
            ClassRoomId = entity.ClassRoomId,
            ClassRoomName = entity.ClassRoom.Name,
            SemesterId = entity.SemesterId,
            SemesterName = $"{entity.Semester.Type} - {entity.Semester.AcademicYear.Name}",
            Title = entity.Title,
            Description = entity.Description,
            MaterialType = entity.MaterialType,
            FilePath = entity.FilePath,
            FileName = entity.FileName,
            ExternalUrl = entity.ExternalUrl,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task DeleteAsync(Guid id, Guid teacherId, bool isAdmin, CancellationToken ct)
    {
        var entity = await _context.LearningMaterials.FindAsync([id], ct);
        if (entity == null)
            throw new NotFoundException("Materi pembelajaran tidak ditemukan");

        if (!isAdmin && entity.TeacherId != teacherId)
            throw new ForbiddenException("Anda tidak memiliki akses untuk menghapus materi ini");

        if (!string.IsNullOrEmpty(entity.FilePath))
        {
            _fileStorage.DeleteFile(entity.FilePath);
        }

        _context.LearningMaterials.Remove(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Learning material {Id} deleted", id);
    }
}
