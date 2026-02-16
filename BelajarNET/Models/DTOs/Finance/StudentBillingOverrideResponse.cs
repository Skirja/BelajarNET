namespace BelajarNET.Models.DTOs.Finance;

public record StudentBillingOverrideResponse
{
    public Guid Id { get; init; }
    public Guid StudentId { get; init; }
    public required string StudentName { get; init; }
    public required string StudentNis { get; init; }
    public Guid BillingTemplateId { get; init; }
    public required string BillingTypeName { get; init; }
    public decimal OriginalAmount { get; init; }
    public decimal CustomAmount { get; init; }
    public string? Reason { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
