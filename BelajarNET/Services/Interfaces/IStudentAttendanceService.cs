using BelajarNET.Models.DTOs.Attendance;
using BelajarNET.Models.DTOs.Common;

namespace BelajarNET.Services.Interfaces;

/// <summary>
/// Service untuk manajemen absensi siswa
/// </summary>
public interface IStudentAttendanceService
{
    /// <summary>
    /// List student attendance dengan filter
    /// </summary>
    Task<PagedResult<StudentAttendanceResponse>> GetAllAsync(
        Guid? scheduleId,
        Guid? studentId,
        Guid? classRoomId,
        DateOnly? startDate,
        DateOnly? endDate,
        int page,
        int pageSize,
        CancellationToken ct);

    /// <summary>
    /// Get attendance by ID
    /// </summary>
    Task<StudentAttendanceResponse?> GetByIdAsync(Guid id, CancellationToken ct);

    /// <summary>
    /// Batch input attendance per pertemuan
    /// </summary>
    Task BatchCreateAsync(BatchStudentAttendanceRequest request, Guid teacherId, CancellationToken ct);

    /// <summary>
    /// Update single attendance record
    /// </summary>
    Task UpdateAsync(Guid id, UpdateStudentAttendanceRequest request, CancellationToken ct);

    /// <summary>
    /// Get rekap kehadiran siswa per semester
    /// </summary>
    Task<StudentAttendanceRecapResponse> GetRecapAsync(Guid studentId, Guid semesterId, CancellationToken ct);
}
