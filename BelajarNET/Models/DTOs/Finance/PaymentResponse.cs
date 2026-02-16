namespace BelajarNET.Models.DTOs.Finance;

public record PaymentResponse
{
    public Guid Id { get; init; }
    public Guid InvoiceId { get; init; }
    public required string InvoiceNumber { get; init; }
    public decimal Amount { get; init; }
    public required string PaymentMethod { get; init; }
    public DateTimeOffset PaymentDate { get; init; }
    public string? Notes { get; init; }
    public string? ReceivedBy { get; init; }
    public string? ExternalTransactionId { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
