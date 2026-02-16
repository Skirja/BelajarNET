namespace BelajarNET.Models.DTOs.Finance;

public record BillingTemplateResponse
{
    public Guid Id { get; init; }
    public Guid BillingTypeId { get; init; }
    public required string BillingTypeName { get; init; }
    public Guid AcademicYearId { get; init; }
    public required string AcademicYearName { get; init; }
    public int? GradeLevel { get; init; }
    public decimal Amount { get; init; }
    public int? DueDay { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
