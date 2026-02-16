namespace BelajarNET.Models.DTOs.Finance;

public record CreateInvoiceRequest
{
    public Guid StudentId { get; init; }
    public Guid BillingTypeId { get; init; }
    public Guid AcademicYearId { get; init; }
    public int? Month { get; init; }
    public int Year { get; init; }
    public decimal Amount { get; init; }
    public DateOnly DueDate { get; init; }
}
