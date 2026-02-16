namespace BelajarNET.Models.Entities;

public class BillingTemplate : BaseEntity
{
    public Guid BillingTypeId { get; set; }
    public Guid AcademicYearId { get; set; }
    public int? GradeLevel { get; set; }
    public decimal Amount { get; set; }
    public int? DueDay { get; set; }

    // Navigation
    public BillingType BillingType { get; set; } = null!;
    public AcademicYear AcademicYear { get; set; } = null!;
    public ICollection<StudentBillingOverride> StudentBillingOverrides { get; set; } = [];
}
