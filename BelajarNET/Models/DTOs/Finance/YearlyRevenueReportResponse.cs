namespace BelajarNET.Models.DTOs.Finance;

public record YearlyRevenueReportResponse
{
    public int Year { get; init; }
    public decimal TotalInvoiced { get; init; }
    public decimal TotalPaid { get; init; }
    public decimal TotalOutstanding { get; init; }
    public decimal TotalLateFee { get; init; }
    public int InvoiceCount { get; init; }
    public int PaidInvoiceCount { get; init; }
    public int UnpaidInvoiceCount { get; init; }
    public int OverdueInvoiceCount { get; init; }
    public List<MonthlyRevenueReportResponse> MonthlyBreakdown { get; init; } = [];
}
