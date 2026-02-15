using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

/// <summary>
/// Absensi guru (check-in/check-out dengan foto)
/// </summary>
public class TeacherAttendance : BaseEntity
{
    public Guid TeacherId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly? CheckInTime { get; set; }
    public TimeOnly? CheckOutTime { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? PhotoPath { get; set; }
    public string? Notes { get; set; }

    // Navigation property
    public Teacher Teacher { get; set; } = null!;
}
