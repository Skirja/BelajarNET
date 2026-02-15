namespace BelajarNET.Models.Entities;

public class AcademicYear : BaseEntity
{
    public required string Name { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsActive { get; set; }

    // Navigation properties
    public ICollection<Semester> Semesters { get; set; } = [];
    public ICollection<ClassRoom> ClassRooms { get; set; } = [];
    public ICollection<ActiveDay> ActiveDays { get; set; } = [];
    public ICollection<Schedule> Schedules { get; set; } = [];
}
