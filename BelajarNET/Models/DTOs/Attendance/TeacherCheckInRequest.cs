using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Attendance;

/// <summary>
/// Request untuk teacher check-in dengan photo upload
/// </summary>
public record TeacherCheckInRequest
{
    public required DateOnly Date { get; init; }
    public required TimeOnly CheckInTime { get; init; }
    public AttendanceStatus Status { get; init; } = AttendanceStatus.Hadir;
    public string? Notes { get; init; }
    public required IFormFile Photo { get; init; }
}
