namespace BelajarNET.Models.DTOs.Finance;

public record CreateBillingTemplateRequest
{
    public Guid BillingTypeId { get; init; }
    public Guid AcademicYearId { get; init; }
    public int? GradeLevel { get; init; }
    public decimal Amount { get; init; }
    public int? DueDay { get; init; }
}
