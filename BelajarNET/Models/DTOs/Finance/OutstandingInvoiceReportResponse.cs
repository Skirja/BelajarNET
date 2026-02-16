namespace BelajarNET.Models.DTOs.Finance;

public record OutstandingInvoiceReportResponse
{
    public required string StudentNis { get; init; }
    public required string StudentName { get; init; }
    public required string ClassName { get; init; }
    public int TotalOutstandingInvoices { get; init; }
    public decimal TotalOutstandingAmount { get; init; }
    public decimal TotalLateFee { get; init; }
    public List<InvoiceResponse> Invoices { get; init; } = [];
}
