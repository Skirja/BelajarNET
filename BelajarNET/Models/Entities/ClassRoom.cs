namespace BelajarNET.Models.Entities;

public class ClassRoom : BaseEntity
{
    public required string Name { get; set; }
    public int GradeLevel { get; set; }
    public string? RoomLocation { get; set; }
    public int Capacity { get; set; }
    public Guid AcademicYearId { get; set; }
    public Guid? HomeroomTeacherId { get; set; }

    // Navigation properties
    public AcademicYear AcademicYear { get; set; } = null!;
    public Teacher? HomeroomTeacher { get; set; }
    public ICollection<Schedule> Schedules { get; set; } = [];
}
