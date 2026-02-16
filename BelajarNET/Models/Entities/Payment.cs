namespace BelajarNET.Models.Entities;

public class Payment : BaseEntity
{
    public Guid InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public required string PaymentMethod { get; set; }
    public DateTimeOffset PaymentDate { get; set; }
    public string? Notes { get; set; }
    public string? ReceivedBy { get; set; }
    public string? ExternalTransactionId { get; set; }

    // Navigation
    public Invoice Invoice { get; set; } = null!;
}
