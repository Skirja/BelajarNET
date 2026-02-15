using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

/// <summary>
/// Absensi siswa per pertemuan (linked to schedule)
/// </summary>
public class StudentAttendance : BaseEntity
{
    public Guid StudentId { get; set; }
    public Guid ScheduleId { get; set; }
    public DateOnly Date { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Notes { get; set; }

    // Navigation properties
    public Student Student { get; set; } = null!;
    public Schedule Schedule { get; set; } = null!;
}
