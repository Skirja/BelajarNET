using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Attendance;

/// <summary>
/// Request untuk update single attendance record
/// </summary>
public record UpdateStudentAttendanceRequest
{
    public required AttendanceStatus Status { get; init; }
    public string? Notes { get; init; }
}
