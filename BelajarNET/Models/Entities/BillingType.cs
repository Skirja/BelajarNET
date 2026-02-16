namespace BelajarNET.Models.Entities;

public class BillingType : BaseEntity
{
    public required string Name { get; set; }
    public bool IsRecurring { get; set; }

    // Navigation
    public ICollection<BillingTemplate> BillingTemplates { get; set; } = [];
    public ICollection<Invoice> Invoices { get; set; } = [];
}
