namespace BelajarNET.Models.Entities;

public class StudentExtracurricular
{
    public Guid Id { get; set; }
    public required Guid StudentId { get; set; }
    public required Guid ExtracurricularId { get; set; }
    public required Guid SemesterId { get; set; }
    public string? Grade { get; set; }
    public string? Description { get; set; }

    // Navigation properties
    public Student? Student { get; set; }
    public Extracurricular? Extracurricular { get; set; }
    public Semester? Semester { get; set; }
}
