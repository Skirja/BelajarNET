using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

public class Teacher : BaseEntity
{
    public Guid UserId { get; set; }
    public string? Nip { get; set; }
    public string? Nuptk { get; set; }
    public required string FullName { get; set; }
    public Gender Gender { get; set; }
    public string? PlaceOfBirth { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? LastEducation { get; set; }
    public string? EmploymentStatus { get; set; }
    public string? PhotoPath { get; set; }

    // Navigation properties
    public ApplicationUser User { get; set; } = null!;
    public ICollection<TeacherSubject> TeacherSubjects { get; set; } = [];
    public ICollection<ClassRoom> HomeroomClasses { get; set; } = [];
    public ICollection<Schedule> Schedules { get; set; } = [];
}
