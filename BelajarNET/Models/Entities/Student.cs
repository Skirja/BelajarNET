using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

public class Student : BaseEntity
{
    public required Guid UserId { get; set; }
    public required string Nis { get; set; }
    public string? Nisn { get; set; }
    public required string FullName { get; set; }
    public required Gender Gender { get; set; }
    public string? PlaceOfBirth { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Religion { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? FatherName { get; set; }
    public string? MotherName { get; set; }
    public string? ParentOccupation { get; set; }
    public string? ParentIncome { get; set; }
    public string? PreviousSchool { get; set; }
    public string? PhotoPath { get; set; }
    public required int EnrollmentYear { get; set; }
    public StudentStatus Status { get; set; }

    // Navigation properties
    public ApplicationUser? User { get; set; }
    public ICollection<StudentClassRoom> StudentClassRooms { get; set; } = new List<StudentClassRoom>();
    public ICollection<ParentStudent> ParentStudents { get; set; } = new List<ParentStudent>();
    public ICollection<StudentExtracurricular> StudentExtracurriculars { get; set; } = new List<StudentExtracurricular>();
}
