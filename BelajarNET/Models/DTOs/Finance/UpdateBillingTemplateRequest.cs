namespace BelajarNET.Models.DTOs.Finance;

public record UpdateBillingTemplateRequest
{
    public decimal Amount { get; init; }
    public int? DueDay { get; init; }
}
