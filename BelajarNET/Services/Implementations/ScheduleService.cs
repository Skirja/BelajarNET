using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Schedule;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class ScheduleService : IScheduleService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ScheduleService> _logger;

    public ScheduleService(AppDbContext context, ILogger<ScheduleService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<ScheduleResponse>> GetAllAsync(
        int page,
        int pageSize,
        Guid? academicYearId,
        Guid? semesterId,
        Guid? classRoomId,
        Guid? teacherId,
        DayOfWeek? dayOfWeek,
        CancellationToken ct)
    {
        var query = _context.Schedules
            .Include(x => x.AcademicYear)
            .Include(x => x.Semester)
            .Include(x => x.ClassRoom)
            .Include(x => x.Subject)
            .Include(x => x.Teacher)
            .AsQueryable();

        if (academicYearId.HasValue)
        {
            query = query.Where(x => x.AcademicYearId == academicYearId.Value);
        }

        if (semesterId.HasValue)
        {
            query = query.Where(x => x.SemesterId == semesterId.Value);
        }

        if (classRoomId.HasValue)
        {
            query = query.Where(x => x.ClassRoomId == classRoomId.Value);
        }

        if (teacherId.HasValue)
        {
            query = query.Where(x => x.TeacherId == teacherId.Value);
        }

        if (dayOfWeek.HasValue)
        {
            query = query.Where(x => x.DayOfWeek == dayOfWeek.Value);
        }

        return await PaginationHelper.CreatePagedResultAsync(
            query.OrderBy(x => x.DayOfWeek).ThenBy(x => x.StartTime),
            page,
            pageSize,
            entity => new ScheduleResponse
            {
                Id = entity.Id,
                AcademicYearId = entity.AcademicYearId,
                AcademicYearName = entity.AcademicYear.Name,
                SemesterId = entity.SemesterId,
                SemesterName = $"{entity.Semester.Type} - {entity.Semester.AcademicYear.Name}",
                ClassRoomId = entity.ClassRoomId,
                ClassRoomName = entity.ClassRoom.Name,
                SubjectId = entity.SubjectId,
                SubjectCode = entity.Subject.Code,
                SubjectName = entity.Subject.Name,
                TeacherId = entity.TeacherId,
                TeacherName = entity.Teacher.FullName,
                DayOfWeek = entity.DayOfWeek,
                DayName = entity.DayOfWeek.ToString(),
                StartTime = entity.StartTime,
                EndTime = entity.EndTime,
                CreatedAt = entity.CreatedAt
            },
            ct);
    }

    public async Task<ScheduleResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.Schedules
            .Include(x => x.AcademicYear)
            .Include(x => x.Semester)
            .Include(x => x.ClassRoom)
            .Include(x => x.Subject)
            .Include(x => x.Teacher)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity is null) return null;

        return new ScheduleResponse
        {
            Id = entity.Id,
            AcademicYearId = entity.AcademicYearId,
            AcademicYearName = entity.AcademicYear.Name,
            SemesterId = entity.SemesterId,
            SemesterName = $"{entity.Semester.Type} - {entity.Semester.AcademicYear.Name}",
            ClassRoomId = entity.ClassRoomId,
            ClassRoomName = entity.ClassRoom.Name,
            SubjectId = entity.SubjectId,
            SubjectCode = entity.Subject.Code,
            SubjectName = entity.Subject.Name,
            TeacherId = entity.TeacherId,
            TeacherName = entity.Teacher.FullName,
            DayOfWeek = entity.DayOfWeek,
            DayName = entity.DayOfWeek.ToString(),
            StartTime = entity.StartTime,
            EndTime = entity.EndTime,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<ScheduleResponse> CreateAsync(CreateScheduleRequest request, CancellationToken ct)
    {
        await ValidateReferencesAsync(request, ct);
        await ValidateActiveDayAsync(request.AcademicYearId, request.DayOfWeek, ct);
        await ValidateOverlapAsync(null, request.ClassRoomId, request.TeacherId, request.DayOfWeek, request.StartTime, request.EndTime, ct);

        var entity = new Schedule
        {
            AcademicYearId = request.AcademicYearId,
            SemesterId = request.SemesterId,
            ClassRoomId = request.ClassRoomId,
            SubjectId = request.SubjectId,
            TeacherId = request.TeacherId,
            DayOfWeek = request.DayOfWeek,
            StartTime = request.StartTime,
            EndTime = request.EndTime
        };

        _context.Schedules.Add(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Jadwal berhasil dibuat");

        return (await GetByIdAsync(entity.Id, ct))!;
    }

    public async Task<ScheduleResponse> UpdateAsync(Guid id, UpdateScheduleRequest request, CancellationToken ct)
    {
        var entity = await _context.Schedules.FindAsync([id], ct);
        if (entity is null)
        {
            throw new NotFoundException($"Jadwal dengan ID '{id}' tidak ditemukan");
        }

        var subject = await _context.Subjects.FindAsync([request.SubjectId], ct);
        if (subject is null)
        {
            throw new NotFoundException($"Mata pelajaran dengan ID '{request.SubjectId}' tidak ditemukan");
        }

        var teacher = await _context.Teachers.FindAsync([request.TeacherId], ct);
        if (teacher is null)
        {
            throw new NotFoundException($"Guru dengan ID '{request.TeacherId}' tidak ditemukan");
        }

        await ValidateActiveDayAsync(entity.AcademicYearId, request.DayOfWeek, ct);
        await ValidateOverlapAsync(id, entity.ClassRoomId, request.TeacherId, request.DayOfWeek, request.StartTime, request.EndTime, ct);

        entity.SubjectId = request.SubjectId;
        entity.TeacherId = request.TeacherId;
        entity.DayOfWeek = request.DayOfWeek;
        entity.StartTime = request.StartTime;
        entity.EndTime = request.EndTime;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Jadwal berhasil diupdate");

        return (await GetByIdAsync(entity.Id, ct))!;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.Schedules.FindAsync([id], ct);
        if (entity is null)
        {
            throw new NotFoundException($"Jadwal dengan ID '{id}' tidak ditemukan");
        }

        _context.Schedules.Remove(entity);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Jadwal berhasil dihapus");
    }

    private async Task ValidateReferencesAsync(CreateScheduleRequest request, CancellationToken ct)
    {
        var academicYear = await _context.AcademicYears.FindAsync([request.AcademicYearId], ct);
        if (academicYear is null)
        {
            throw new NotFoundException($"Tahun akademik dengan ID '{request.AcademicYearId}' tidak ditemukan");
        }

        var semester = await _context.Semesters.FindAsync([request.SemesterId], ct);
        if (semester is null)
        {
            throw new NotFoundException($"Semester dengan ID '{request.SemesterId}' tidak ditemukan");
        }

        var classRoom = await _context.ClassRooms.FindAsync([request.ClassRoomId], ct);
        if (classRoom is null)
        {
            throw new NotFoundException($"Kelas dengan ID '{request.ClassRoomId}' tidak ditemukan");
        }

        var subject = await _context.Subjects.FindAsync([request.SubjectId], ct);
        if (subject is null)
        {
            throw new NotFoundException($"Mata pelajaran dengan ID '{request.SubjectId}' tidak ditemukan");
        }

        var teacher = await _context.Teachers.FindAsync([request.TeacherId], ct);
        if (teacher is null)
        {
            throw new NotFoundException($"Guru dengan ID '{request.TeacherId}' tidak ditemukan");
        }
    }

    private async Task ValidateActiveDayAsync(Guid academicYearId, DayOfWeek dayOfWeek, CancellationToken ct)
    {
        var activeDay = await _context.ActiveDays
            .FirstOrDefaultAsync(x => x.AcademicYearId == academicYearId && x.DayOfWeek == dayOfWeek, ct);

        if (activeDay is null || !activeDay.IsActive)
        {
            throw new BadRequestException($"Hari {dayOfWeek} tidak aktif untuk tahun akademik ini");
        }
    }

    private async Task ValidateOverlapAsync(
        Guid? scheduleId,
        Guid classRoomId,
        Guid teacherId,
        DayOfWeek dayOfWeek,
        TimeOnly startTime,
        TimeOnly endTime,
        CancellationToken ct)
    {
        var query = _context.Schedules
            .Where(x => x.DayOfWeek == dayOfWeek && 
                       x.StartTime < endTime && 
                       x.EndTime > startTime);

        if (scheduleId.HasValue)
        {
            query = query.Where(x => x.Id != scheduleId.Value);
        }

        var teacherConflict = await query
            .Include(x => x.Subject)
            .Where(x => x.TeacherId == teacherId)
            .FirstOrDefaultAsync(ct);

        if (teacherConflict is not null)
        {
            throw new ConflictException(
                $"Guru bentrok dengan jadwal mata pelajaran {teacherConflict.Subject.Name} " +
                $"pada hari {dayOfWeek} jam {teacherConflict.StartTime:HH:mm}-{teacherConflict.EndTime:HH:mm}");
        }

        var classRoomConflict = await query
            .Include(x => x.Subject)
            .Where(x => x.ClassRoomId == classRoomId)
            .FirstOrDefaultAsync(ct);

        if (classRoomConflict is not null)
        {
            throw new ConflictException(
                $"Kelas bentrok dengan jadwal mata pelajaran {classRoomConflict.Subject.Name} " +
                $"pada hari {dayOfWeek} jam {classRoomConflict.StartTime:HH:mm}-{classRoomConflict.EndTime:HH:mm}");
        }
    }
}
