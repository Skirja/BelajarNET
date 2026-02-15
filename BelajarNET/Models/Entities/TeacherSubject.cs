namespace BelajarNET.Models.Entities;

public class TeacherSubject
{
    public Guid TeacherId { get; set; }
    public Guid SubjectId { get; set; }

    // Navigation properties
    public Teacher Teacher { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
}
