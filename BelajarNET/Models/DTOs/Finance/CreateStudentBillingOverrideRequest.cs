namespace BelajarNET.Models.DTOs.Finance;

public record CreateStudentBillingOverrideRequest
{
    public Guid StudentId { get; init; }
    public Guid BillingTemplateId { get; init; }
    public decimal CustomAmount { get; init; }
    public string? Reason { get; init; }
}
