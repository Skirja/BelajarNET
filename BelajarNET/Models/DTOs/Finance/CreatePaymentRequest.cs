namespace BelajarNET.Models.DTOs.Finance;

public record CreatePaymentRequest
{
    public Guid InvoiceId { get; init; }
    public decimal Amount { get; init; }
    public required string PaymentMethod { get; init; }
    public DateTimeOffset? PaymentDate { get; init; }
    public string? Notes { get; init; }
    public string? ReceivedBy { get; init; }
}
