using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Finance;

public record LateFeeConfigRequest
{
    public Guid AcademicYearId { get; init; }
    public bool IsEnabled { get; init; }
    public LateFeeType FeeType { get; init; }
    public decimal Amount { get; init; }
    public decimal? MaxFee { get; init; }
}
