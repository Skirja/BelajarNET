using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Attendance;

/// <summary>
/// Response untuk teacher attendance record
/// </summary>
public record TeacherAttendanceResponse
{
    public Guid Id { get; init; }
    public Guid TeacherId { get; init; }
    public string TeacherName { get; init; } = string.Empty;
    public string? TeacherNip { get; init; }
    public DateOnly Date { get; init; }
    public TimeOnly? CheckInTime { get; init; }
    public TimeOnly? CheckOutTime { get; init; }
    public AttendanceStatus Status { get; init; }
    public string? PhotoPath { get; init; }
    public string? Notes { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
