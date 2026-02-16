namespace BelajarNET.Models.DTOs.Finance;

public record UpdateStudentBillingOverrideRequest
{
    public decimal CustomAmount { get; init; }
    public string? Reason { get; init; }
}
