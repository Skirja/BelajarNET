namespace BelajarNET.Models.Entities;

public class Subject : BaseEntity
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    public Guid CurriculumId { get; set; }
    public string? Description { get; set; }

    // Navigation properties
    public Curriculum Curriculum { get; set; } = null!;
    public ICollection<TeacherSubject> TeacherSubjects { get; set; } = [];
    public ICollection<Schedule> Schedules { get; set; } = [];
}
