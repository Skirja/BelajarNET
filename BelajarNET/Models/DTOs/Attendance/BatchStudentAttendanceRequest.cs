using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Attendance;

/// <summary>
/// Request untuk batch input absensi siswa per pertemuan
/// </summary>
public record BatchStudentAttendanceRequest
{
    public required Guid ScheduleId { get; init; }
    public required DateOnly Date { get; init; }
    public required List<StudentAttendanceItem> Attendances { get; init; }
}

public record StudentAttendanceItem
{
    public required Guid StudentId { get; init; }
    public required AttendanceStatus Status { get; init; }
    public string? Notes { get; init; }
}
