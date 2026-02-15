namespace BelajarNET.Models.Entities;

public class Schedule : BaseEntity
{
    public Guid AcademicYearId { get; set; }
    public Guid SemesterId { get; set; }
    public Guid ClassRoomId { get; set; }
    public Guid SubjectId { get; set; }
    public Guid TeacherId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

    // Navigation properties
    public AcademicYear AcademicYear { get; set; } = null!;
    public Semester Semester { get; set; } = null!;
    public ClassRoom ClassRoom { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
    public Teacher Teacher { get; set; } = null!;
}
