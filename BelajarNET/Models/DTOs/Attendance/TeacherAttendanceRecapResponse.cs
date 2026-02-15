namespace BelajarNET.Models.DTOs.Attendance;

/// <summary>
/// Rekap kehadiran guru
/// </summary>
public record TeacherAttendanceRecapResponse
{
    public Guid TeacherId { get; init; }
    public string TeacherName { get; init; } = string.Empty;
    public string? TeacherNip { get; init; }
    public int TotalPresent { get; init; }
    public int TotalExcused { get; init; }
    public int TotalSick { get; init; }
    public int TotalAbsent { get; init; }
    public int TotalDays { get; init; }
    public decimal AttendancePercentage { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
}
