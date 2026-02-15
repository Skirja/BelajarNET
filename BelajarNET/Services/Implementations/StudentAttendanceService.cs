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

public class StudentAttendanceService : IStudentAttendanceService
{
    private readonly AppDbContext _context;
    private readonly ILogger<StudentAttendanceService> _logger;

    public StudentAttendanceService(AppDbContext context, ILogger<StudentAttendanceService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<StudentAttendanceResponse>> GetAllAsync(
        Guid? scheduleId,
        Guid? studentId,
        Guid? classRoomId,
        DateOnly? startDate,
        DateOnly? endDate,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _context.StudentAttendances
            .Include(x => x.Student)
            .Include(x => x.Schedule)
                .ThenInclude(s => s.Subject)
            .Include(x => x.Schedule)
                .ThenInclude(s => s.ClassRoom)
            .AsQueryable();

        if (scheduleId.HasValue)
            query = query.Where(x => x.ScheduleId == scheduleId.Value);

        if (studentId.HasValue)
            query = query.Where(x => x.StudentId == studentId.Value);

        if (classRoomId.HasValue)
            query = query.Where(x => x.Schedule.ClassRoomId == classRoomId.Value);

        if (startDate.HasValue)
            query = query.Where(x => x.Date >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(x => x.Date <= endDate.Value);

        query = query.OrderByDescending(x => x.Date).ThenBy(x => x.Student.FullName);

        return await PaginationHelper.CreatePagedResultAsync(
            query,
            page,
            pageSize,
            entity => new StudentAttendanceResponse
            {
                Id = entity.Id,
                StudentId = entity.StudentId,
                StudentName = entity.Student.FullName,
                StudentNis = entity.Student.Nis,
                ScheduleId = entity.ScheduleId,
                SubjectName = entity.Schedule.Subject.Name,
                ClassName = entity.Schedule.ClassRoom.Name,
                Date = entity.Date,
                Status = entity.Status,
                Notes = entity.Notes,
                CreatedAt = entity.CreatedAt
            },
            ct);
    }

    public async Task<StudentAttendanceResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var entity = await _context.StudentAttendances
            .Include(x => x.Student)
            .Include(x => x.Schedule)
                .ThenInclude(s => s.Subject)
            .Include(x => x.Schedule)
                .ThenInclude(s => s.ClassRoom)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity is null)
            return null;

        return new StudentAttendanceResponse
        {
            Id = entity.Id,
            StudentId = entity.StudentId,
            StudentName = entity.Student.FullName,
            StudentNis = entity.Student.Nis,
            ScheduleId = entity.ScheduleId,
            SubjectName = entity.Schedule.Subject.Name,
            ClassName = entity.Schedule.ClassRoom.Name,
            Date = entity.Date,
            Status = entity.Status,
            Notes = entity.Notes,
            CreatedAt = entity.CreatedAt
        };
    }

    public async Task BatchCreateAsync(BatchStudentAttendanceRequest request, Guid teacherId, CancellationToken ct)
    {
        // Validasi schedule exists dan guru adalah pengajar
        var schedule = await _context.Schedules
            .Include(s => s.ClassRoom)
            .FirstOrDefaultAsync(x => x.Id == request.ScheduleId, ct);

        if (schedule is null)
            throw new NotFoundException("Jadwal tidak ditemukan");

        if (schedule.TeacherId != teacherId)
            throw new ForbiddenException("Anda tidak berhak input absensi untuk jadwal ini");

        // Cek duplikasi: sudah ada absensi untuk schedule + date ini?
        var existingAttendances = await _context.StudentAttendances
            .Where(x => x.ScheduleId == request.ScheduleId && x.Date == request.Date)
            .ToListAsync(ct);

        if (existingAttendances.Any())
        {
            // Update existing attendance
            foreach (var item in request.Attendances)
            {
                var existing = existingAttendances.FirstOrDefault(x => x.StudentId == item.StudentId);
                if (existing is not null)
                {
                    existing.Status = item.Status;
                    existing.Notes = item.Notes;
                }
                else
                {
                    // Siswa baru, tambahkan
                    var newAttendance = new StudentAttendance
                    {
                        StudentId = item.StudentId,
                        ScheduleId = request.ScheduleId,
                        Date = request.Date,
                        Status = item.Status,
                        Notes = item.Notes
                    };
                    _context.StudentAttendances.Add(newAttendance);
                }
            }
        }
        else
        {
            // Create new attendances
            var attendances = request.Attendances.Select(item => new StudentAttendance
            {
                StudentId = item.StudentId,
                ScheduleId = request.ScheduleId,
                Date = request.Date,
                Status = item.Status,
                Notes = item.Notes
            }).ToList();

            _context.StudentAttendances.AddRange(attendances);
        }

        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Batch attendance created for schedule {ScheduleId} on {Date} by teacher {TeacherId}",
            request.ScheduleId, request.Date, teacherId);
    }

    public async Task UpdateAsync(Guid id, UpdateStudentAttendanceRequest request, CancellationToken ct)
    {
        var entity = await _context.StudentAttendances.FindAsync(new object[] { id }, ct);
        if (entity is null)
            throw new NotFoundException("Data absensi tidak ditemukan");

        entity.Status = request.Status;
        entity.Notes = request.Notes;

        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Attendance {Id} updated", id);
    }

    public async Task<StudentAttendanceRecapResponse> GetRecapAsync(Guid studentId, Guid semesterId, CancellationToken ct)
    {
        var student = await _context.Students
            .Include(s => s.User)
            .FirstOrDefaultAsync(x => x.Id == studentId, ct);

        if (student is null)
            throw new NotFoundException("Siswa tidak ditemukan");

        var semester = await _context.Semesters
            .Include(s => s.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == semesterId, ct);

        if (semester is null)
            throw new NotFoundException("Semester tidak ditemukan");

        // Get student's class for this semester
        var studentClass = await _context.StudentClassRooms
            .Include(sc => sc.ClassRoom)
            .FirstOrDefaultAsync(x => x.StudentId == studentId && x.SemesterId == semesterId, ct);

        if (studentClass is null)
            throw new NotFoundException("Siswa belum ditempatkan di kelas untuk semester ini");

        // Get all attendance for this student in this semester
        var attendances = await _context.StudentAttendances
            .Include(a => a.Schedule)
                .ThenInclude(s => s.Subject)
            .Where(a => a.StudentId == studentId &&
                       a.Schedule.SemesterId == semesterId)
            .ToListAsync(ct);

        // Calculate totals
        var totalPresent = attendances.Count(a => a.Status == AttendanceStatus.Hadir);
        var totalExcused = attendances.Count(a => a.Status == AttendanceStatus.Izin);
        var totalSick = attendances.Count(a => a.Status == AttendanceStatus.Sakit);
        var totalAbsent = attendances.Count(a => a.Status == AttendanceStatus.Alpha);
        var totalMeetings = attendances.Count;

        var attendancePercentage = totalMeetings > 0
            ? Math.Round((decimal)totalPresent / totalMeetings * 100, 2)
            : 0;

        // Group by subject for details
        var subjectDetails = attendances
            .GroupBy(a => new { a.Schedule.SubjectId, a.Schedule.Subject.Name })
            .Select(g => new SubjectAttendanceDetail
            {
                SubjectId = g.Key.SubjectId,
                SubjectName = g.Key.Name,
                Present = g.Count(a => a.Status == AttendanceStatus.Hadir),
                Excused = g.Count(a => a.Status == AttendanceStatus.Izin),
                Sick = g.Count(a => a.Status == AttendanceStatus.Sakit),
                Absent = g.Count(a => a.Status == AttendanceStatus.Alpha),
                TotalMeetings = g.Count()
            })
            .OrderBy(s => s.SubjectName)
            .ToList();

        return new StudentAttendanceRecapResponse
        {
            StudentId = studentId,
            StudentName = student.FullName,
            StudentNis = student.Nis,
            ClassName = studentClass.ClassRoom?.Name ?? string.Empty,
            SemesterId = semesterId,
            SemesterName = $"{semester.Type} - {semester.AcademicYear.Name}",
            TotalPresent = totalPresent,
            TotalExcused = totalExcused,
            TotalSick = totalSick,
            TotalAbsent = totalAbsent,
            TotalMeetings = totalMeetings,
            AttendancePercentage = attendancePercentage,
            SubjectDetails = subjectDetails
        };
    }
}
