namespace BelajarNET.Models.DTOs.Finance;

public record MonthlyRevenueReportResponse
{
    public int Year { get; init; }
    public int Month { get; init; }
    public required string MonthName { get; init; }
    public decimal TotalInvoiced { get; init; }
    public decimal TotalPaid { get; init; }
    public decimal TotalOutstanding { get; init; }
    public decimal TotalLateFee { get; init; }
    public int InvoiceCount { get; init; }
    public int PaidInvoiceCount { get; init; }
    public int UnpaidInvoiceCount { get; init; }
    public int OverdueInvoiceCount { get; init; }
}
