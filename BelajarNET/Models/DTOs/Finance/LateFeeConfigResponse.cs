using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Finance;

public record LateFeeConfigResponse
{
    public Guid Id { get; init; }
    public Guid AcademicYearId { get; init; }
    public required string AcademicYearName { get; init; }
    public bool IsEnabled { get; init; }
    public LateFeeType FeeType { get; init; }
    public decimal Amount { get; init; }
    public decimal? MaxFee { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
