using BelajarNET.Models.DTOs.Attendance;
using BelajarNET.Models.DTOs.Common;

namespace BelajarNET.Services.Interfaces;

/// <summary>
/// Service untuk manajemen absensi guru
/// </summary>
public interface ITeacherAttendanceService
{
    /// <summary>
    /// List teacher attendance dengan filter
    /// </summary>
    Task<PagedResult<TeacherAttendanceResponse>> GetAllAsync(
        Guid? teacherId,
        DateOnly? startDate,
        DateOnly? endDate,
        int page,
        int pageSize,
        CancellationToken ct);

    /// <summary>
    /// Get attendance by ID
    /// </summary>
    Task<TeacherAttendanceResponse?> GetByIdAsync(Guid id, CancellationToken ct);

    /// <summary>
    /// Teacher check-in dengan photo upload
    /// </summary>
    Task<TeacherAttendanceResponse> CheckInAsync(Guid teacherId, TeacherCheckInRequest request, CancellationToken ct);

    /// <summary>
    /// Teacher check-out
    /// </summary>
    Task CheckOutAsync(Guid id, TeacherCheckOutRequest request, CancellationToken ct);

    /// <summary>
    /// Get rekap kehadiran guru
    /// </summary>
    Task<TeacherAttendanceRecapResponse> GetRecapAsync(Guid teacherId, DateOnly startDate, DateOnly endDate, CancellationToken ct);
}
