namespace BelajarNET.Models.Entities;

public class Extracurricular : BaseEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public Guid? SupervisorTeacherId { get; set; }
    public required Guid AcademicYearId { get; set; }

    // Navigation properties
    public Teacher? SupervisorTeacher { get; set; }
    public AcademicYear? AcademicYear { get; set; }
    public ICollection<StudentExtracurricular> StudentExtracurriculars { get; set; } = new List<StudentExtracurricular>();
}
