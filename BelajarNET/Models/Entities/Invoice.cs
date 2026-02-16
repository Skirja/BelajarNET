using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

public class Invoice : BaseEntity
{
    public required string InvoiceNumber { get; set; }
    public Guid StudentId { get; set; }
    public Guid BillingTypeId { get; set; }
    public Guid AcademicYearId { get; set; }
    public int? Month { get; set; }
    public int Year { get; set; }
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal LateFee { get; set; }
    public DateOnly DueDate { get; set; }
    public InvoiceStatus Status { get; set; }

    // Navigation
    public Student Student { get; set; } = null!;
    public BillingType BillingType { get; set; } = null!;
    public AcademicYear AcademicYear { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = [];
}
