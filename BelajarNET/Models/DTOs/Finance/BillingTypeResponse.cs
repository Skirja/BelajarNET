namespace BelajarNET.Models.DTOs.Finance;

public record BillingTypeResponse
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public bool IsRecurring { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
