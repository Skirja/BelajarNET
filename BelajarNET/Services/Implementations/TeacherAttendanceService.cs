using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Helpers;
using BelajarNET.Models.DTOs.Attendance;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.Entities;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class TeacherAttendanceService : ITeacherAttendanceService
{
    private readonly AppDbContext _context;
    private readonly ILogger<TeacherAttendanceService> _logger;
    private readonly IWebHostEnvironment _environment;

    public TeacherAttendanceService(
        AppDbContext context,
        ILogger<TeacherAttendanceService> logger,
        IWebHostEnvironment environment)
    {
        _context = context;
        _logger = logger;
        _environment = environment;
    }

    public async Task<PagedResult<TeacherAttendanceResponse>> GetAllAsync(
        Guid? teacherId,
        DateOnly? startDate,
        DateOnly? endDate,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _context.TeacherAttendances
            .Include(x => x.Teacher)
            .AsQueryable();

        if (teacherId.HasValue)
            query = query.Where(x => x.TeacherId == teacherId.Value);

        if (startDate.HasValue)
            query = query.Where(x => x.Date >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(x => x.Date <= endDate.Value);

        query = query.OrderByDescending(x => x.Date).ThenBy(x => x.Teacher.FullName);

        return await PaginationHelper.CreatePagedResultAsync(
            query,
            page,
            pageSize,
            entity => new TeacherAttendanceResponse
            {
                Id = entity.Id,
                TeacherId = entity.TeacherId,
                TeacherName = entity.Teacher.FullName,
                TeacherNip = entity.Teacher.Nip,
                Date = entity.Date,
                CheckInTime = entity.CheckInTime,
                CheckOutTime = entity.CheckOutTime,
                Status = entity.Status,
                PhotoPath = entity.PhotoPath,
                Notes = entity.Notes,
                CreatedAt = entity.CreatedAt
            },
            ct);
    }

    public async Task<TeacherAttendanceResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.TeacherAttendances
            .Include(x => x.Teacher)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity is null)
            return null;

        return new TeacherAttendanceResponse
        {
            Id = entity.Id,
            TeacherId = entity.TeacherId,
            TeacherName = entity.Teacher.FullName,
            TeacherNip = entity.Teacher.Nip,
            Date = entity.Date,
            CheckInTime = entity.CheckInTime,
            CheckOutTime = entity.CheckOutTime,
            Status = entity.Status,
            PhotoPath = entity.PhotoPath,
            Notes = entity.Notes,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task<TeacherAttendanceResponse> CheckInAsync(Guid teacherId, TeacherCheckInRequest request, CancellationToken ct)
    {
        // Validasi teacher exists
        var teacher = await _context.Teachers.FindAsync(new object[] { teacherId }, ct);
        if (teacher is null)
            throw new NotFoundException("Data guru tidak ditemukan");

        // Cek apakah sudah check-in hari ini
        var existing = await _context.TeacherAttendances
            .FirstOrDefaultAsync(x => x.TeacherId == teacherId && x.Date == request.Date, ct);

        if (existing is not null)
            throw new ConflictException("Anda sudah check-in untuk hari ini");

        // Upload photo
        var photoPath = await SavePhotoAsync(teacherId, request.Date, request.Photo, ct);

        // Create attendance record
        var attendance = new TeacherAttendance
        {
            TeacherId = teacherId,
            Date = request.Date,
            CheckInTime = request.CheckInTime,
            Status = request.Status,
            PhotoPath = photoPath,
            Notes = request.Notes
        };

        _context.TeacherAttendances.Add(attendance);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Teacher {TeacherId} checked in on {Date} at {Time}",
            teacherId, request.Date, request.CheckInTime);

        return new TeacherAttendanceResponse
        {
            Id = attendance.Id,
            TeacherId = attendance.TeacherId,
            TeacherName = teacher.FullName,
            TeacherNip = teacher.Nip,
            Date = attendance.Date,
            CheckInTime = attendance.CheckInTime,
            CheckOutTime = attendance.CheckOutTime,
            Status = attendance.Status,
            PhotoPath = attendance.PhotoPath,
            Notes = attendance.Notes,
            CreatedAt = attendance.CreatedAt
        };
    }

    public async Task CheckOutAsync(Guid id, TeacherCheckOutRequest request, CancellationToken ct)
    {
        var entity = await _context.TeacherAttendances.FindAsync(new object[] { id }, ct);
        if (entity is null)
            throw new NotFoundException("Data absensi tidak ditemukan");

        if (entity.CheckOutTime.HasValue)
            throw new ConflictException("Anda sudah check-out");

        entity.CheckOutTime = request.CheckOutTime;
        if (!string.IsNullOrWhiteSpace(request.Notes))
            entity.Notes = request.Notes;

        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Teacher attendance {Id} checked out at {Time}", id, request.CheckOutTime);
    }

    public async Task<TeacherAttendanceRecapResponse> GetRecapAsync(Guid teacherId, DateOnly startDate, DateOnly endDate, CancellationToken ct)
    {
        var teacher = await _context.Teachers.FindAsync(new object[] { teacherId }, ct);
        if (teacher is null)
            throw new NotFoundException("Data guru tidak ditemukan");

        var attendances = await _context.TeacherAttendances
            .Where(x => x.TeacherId == teacherId &&
                       x.Date >= startDate &&
                       x.Date <= endDate)
            .ToListAsync(ct);

        var totalPresent = attendances.Count(a => a.Status == AttendanceStatus.Hadir);
        var totalExcused = attendances.Count(a => a.Status == AttendanceStatus.Izin);
        var totalSick = attendances.Count(a => a.Status == AttendanceStatus.Sakit);
        var totalAbsent = attendances.Count(a => a.Status == AttendanceStatus.Alpha);
        var totalDays = attendances.Count;

        var attendancePercentage = totalDays > 0
            ? Math.Round((decimal)totalPresent / totalDays * 100, 2)
            : 0;

        return new TeacherAttendanceRecapResponse
        {
            TeacherId = teacherId,
            TeacherName = teacher.FullName,
            TeacherNip = teacher.Nip,
            TotalPresent = totalPresent,
            TotalExcused = totalExcused,
            TotalSick = totalSick,
            TotalAbsent = totalAbsent,
            TotalDays = totalDays,
            AttendancePercentage = attendancePercentage,
            StartDate = startDate,
            EndDate = endDate
        };
    }

    private async Task<string> SavePhotoAsync(Guid teacherId, DateOnly date, IFormFile photo, CancellationToken ct)
    {
        // Create directory if not exists: wwwroot/uploads/teacher-attendance/{YYYY-MM-DD}/
        var dateFolder = date.ToString("yyyy-MM-dd");
        var uploadPath = Path.Combine(_environment.WebRootPath, "uploads", "teacher-attendance", dateFolder);
        Directory.CreateDirectory(uploadPath);

        // Generate unique filename: {teacherId}_{guid}.{extension}
        var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();
        var fileName = $"{teacherId}_{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadPath, fileName);

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await photo.CopyToAsync(stream, ct);
        }

        // Return relative path
        return Path.Combine("uploads", "teacher-attendance", dateFolder, fileName).Replace("\\", "/");
    }
}
