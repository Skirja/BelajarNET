namespace BelajarNET.Models.Entities;

public class PpdbQuota : BaseEntity
{
    public required Guid AcademicYearId { get; set; }
    public required int GradeLevel { get; set; }
    public required int QuotaPerGrade { get; set; }

    // Navigation property
    public AcademicYear? AcademicYear { get; set; }
}
