using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

public class Semester : BaseEntity
{
    public Guid AcademicYearId { get; set; }
    public SemesterType Type { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public bool IsActive { get; set; }

    // Navigation properties
    public AcademicYear AcademicYear { get; set; } = null!;
    public ICollection<Schedule> Schedules { get; set; } = [];
}
