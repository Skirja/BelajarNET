namespace BelajarNET.Models.DTOs.Finance;

public record CreateBillingTypeRequest
{
    public required string Name { get; init; }
    public bool IsRecurring { get; init; }
}
