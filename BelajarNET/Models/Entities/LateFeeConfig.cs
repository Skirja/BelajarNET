using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

public class LateFeeConfig : BaseEntity
{
    public Guid AcademicYearId { get; set; }
    public bool IsEnabled { get; set; }
    public LateFeeType FeeType { get; set; }
    public decimal Amount { get; set; }
    public decimal? MaxFee { get; set; }

    // Navigation
    public AcademicYear AcademicYear { get; set; } = null!;
}
