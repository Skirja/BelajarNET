namespace BelajarNET.Models.Entities;

public class StudentClassRoom
{
    public Guid Id { get; set; }
    public required Guid StudentId { get; set; }
    public required Guid ClassRoomId { get; set; }
    public required Guid AcademicYearId { get; set; }
    public required Guid SemesterId { get; set; }

    // Navigation properties
    public Student? Student { get; set; }
    public ClassRoom? ClassRoom { get; set; }
    public AcademicYear? AcademicYear { get; set; }
    public Semester? Semester { get; set; }
}
