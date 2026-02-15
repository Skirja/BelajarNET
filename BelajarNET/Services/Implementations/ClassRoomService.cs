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

public class ClassRoomService : IClassRoomService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ClassRoomService> _logger;

    public ClassRoomService(AppDbContext context, ILogger<ClassRoomService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<ClassRoomResponse>> GetAllAsync(int page, int pageSize, Guid? academicYearId, int? gradeLevel, CancellationToken ct)
    {
        var query = _context.ClassRooms
            .Include(x => x.AcademicYear)
            .Include(x => x.HomeroomTeacher)
            .AsQueryable();

        if (academicYearId.HasValue)
        {
            query = query.Where(x => x.AcademicYearId == academicYearId.Value);
        }

        if (gradeLevel.HasValue)
        {
            query = query.Where(x => x.GradeLevel == gradeLevel.Value);
        }

        return await PaginationHelper.CreatePagedResultAsync(
            query.OrderBy(x => x.GradeLevel).ThenBy(x => x.Name),
            page,
            pageSize,
            entity => new ClassRoomResponse
            {
                Id = entity.Id,
                Name = entity.Name,
                GradeLevel = entity.GradeLevel,
                RoomLocation = entity.RoomLocation,
                Capacity = entity.Capacity,
                AcademicYearId = entity.AcademicYearId,
                AcademicYearName = entity.AcademicYear.Name,
                HomeroomTeacherId = entity.HomeroomTeacherId,
                HomeroomTeacherName = entity.HomeroomTeacher?.FullName,
                CreatedAt = entity.CreatedAt
            },
            ct);
    }

    public async Task<ClassRoomResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.ClassRooms
            .Include(x => x.AcademicYear)
            .Include(x => x.HomeroomTeacher)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity is null) return null;

        return new ClassRoomResponse
        {
            Id = entity.Id,
            Name = entity.Name,
            GradeLevel = entity.GradeLevel,
            RoomLocation = entity.RoomLocation,
            Capacity = entity.Capacity,
            AcademicYearId = entity.AcademicYearId,
            AcademicYearName = entity.AcademicYear.Name,
            HomeroomTeacherId = entity.HomeroomTeacherId,
            HomeroomTeacherName = entity.HomeroomTeacher?.FullName,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<ClassRoomResponse> CreateAsync(CreateClassRoomRequest request, CancellationToken ct)
    {
        var academicYear = await _context.AcademicYears.FindAsync([request.AcademicYearId], ct);
        if (academicYear is null)
        {
            throw new NotFoundException($"Tahun akademik dengan ID '{request.AcademicYearId}' tidak ditemukan");
        }

        if (request.HomeroomTeacherId.HasValue)
        {
            var teacher = await _context.Teachers.FindAsync([request.HomeroomTeacherId.Value], ct);
            if (teacher is null)
            {
                throw new NotFoundException($"Guru dengan ID '{request.HomeroomTeacherId.Value}' tidak ditemukan");
            }
        }

        var exists = await _context.ClassRooms
            .AnyAsync(x => x.Name == request.Name && x.AcademicYearId == request.AcademicYearId, ct);

        if (exists)
        {
            throw new ConflictException($"Kelas '{request.Name}' untuk tahun akademik '{academicYear.Name}' sudah ada");
        }

        var entity = new ClassRoom
        {
            Name = request.Name,
            GradeLevel = request.GradeLevel,
            RoomLocation = request.RoomLocation,
            Capacity = request.Capacity,
            AcademicYearId = request.AcademicYearId,
            HomeroomTeacherId = request.HomeroomTeacherId
        };

        _context.ClassRooms.Add(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Kelas {Name} berhasil dibuat", entity.Name);

        return (await GetByIdAsync(entity.Id, ct))!;
    }

    public async Task<ClassRoomResponse> UpdateAsync(Guid id, UpdateClassRoomRequest request, CancellationToken ct)
    {
        var entity = await _context.ClassRooms
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity is null)
        {
            throw new NotFoundException($"Kelas dengan ID '{id}' tidak ditemukan");
        }

        if (request.HomeroomTeacherId.HasValue)
        {
            var teacher = await _context.Teachers.FindAsync([request.HomeroomTeacherId.Value], ct);
            if (teacher is null)
            {
                throw new NotFoundException($"Guru dengan ID '{request.HomeroomTeacherId.Value}' tidak ditemukan");
            }
        }

        var duplicateName = await _context.ClassRooms
            .AnyAsync(x => x.Name == request.Name && x.AcademicYearId == entity.AcademicYearId && x.Id != id, ct);

        if (duplicateName)
        {
            throw new ConflictException($"Kelas '{request.Name}' untuk tahun akademik '{entity.AcademicYear.Name}' sudah ada");
        }

        entity.Name = request.Name;
        entity.GradeLevel = request.GradeLevel;
        entity.RoomLocation = request.RoomLocation;
        entity.Capacity = request.Capacity;
        entity.HomeroomTeacherId = request.HomeroomTeacherId;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Kelas {Name} berhasil diupdate", entity.Name);

        return (await GetByIdAsync(entity.Id, ct))!;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.ClassRooms.FindAsync([id], ct);
        if (entity is null)
        {
            throw new NotFoundException($"Kelas dengan ID '{id}' tidak ditemukan");
        }

        _context.ClassRooms.Remove(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Kelas {Name} berhasil dihapus", entity.Name);
    }
}
