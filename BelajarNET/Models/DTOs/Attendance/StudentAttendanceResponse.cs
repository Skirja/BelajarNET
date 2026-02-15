using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Attendance;

/// <summary>
/// Response untuk student attendance record
/// </summary>
public record StudentAttendanceResponse
{
    public Guid Id { get; init; }
    public Guid StudentId { get; init; }
    public string StudentName { get; init; } = string.Empty;
    public string StudentNis { get; init; } = string.Empty;
    public Guid ScheduleId { get; init; }
    public string SubjectName { get; init; } = string.Empty;
    public string ClassName { get; init; } = string.Empty;
    public DateOnly Date { get; init; }
    public AttendanceStatus Status { get; init; }
    public string? Notes { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
