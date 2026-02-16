using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Finance;

public record InvoiceDetailResponse
{
    public Guid Id { get; init; }
    public required string InvoiceNumber { get; init; }
    public Guid StudentId { get; init; }
    public required string StudentName { get; init; }
    public required string StudentNis { get; init; }
    public Guid BillingTypeId { get; init; }
    public required string BillingTypeName { get; init; }
    public Guid AcademicYearId { get; init; }
    public required string AcademicYearName { get; init; }
    public int? Month { get; init; }
    public int Year { get; init; }
    public decimal Amount { get; init; }
    public decimal PaidAmount { get; init; }
    public decimal RemainingAmount { get; init; }
    public decimal LateFee { get; init; }
    public DateOnly DueDate { get; init; }
    public InvoiceStatus Status { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public List<PaymentResponse> Payments { get; init; } = [];
}
