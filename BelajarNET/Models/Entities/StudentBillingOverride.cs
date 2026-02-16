namespace BelajarNET.Models.Entities;

public class StudentBillingOverride : BaseEntity
{
    public Guid StudentId { get; set; }
    public Guid BillingTemplateId { get; set; }
    public decimal CustomAmount { get; set; }
    public string? Reason { get; set; }

    // Navigation
    public Student Student { get; set; } = null!;
    public BillingTemplate BillingTemplate { get; set; } = null!;
}
