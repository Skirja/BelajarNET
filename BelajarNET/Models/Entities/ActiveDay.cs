namespace BelajarNET.Models.Entities;

public class ActiveDay : BaseEntity
{
    public Guid AcademicYearId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public bool IsActive { get; set; }

    // Navigation properties
    public AcademicYear AcademicYear { get; set; } = null!;
}
