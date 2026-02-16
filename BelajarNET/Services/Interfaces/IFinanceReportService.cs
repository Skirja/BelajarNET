using BelajarNET.Models.DTOs.Finance;

namespace BelajarNET.Services.Interfaces;

public interface IFinanceReportService
{
    Task<MonthlyRevenueReportResponse> GetMonthlyReportAsync(int year, int month, CancellationToken ct);
    Task<YearlyRevenueReportResponse> GetYearlyReportAsync(int year, CancellationToken ct);
    Task<List<OutstandingInvoiceReportResponse>> GetOutstandingInvoicesReportAsync(Guid? classRoomId, CancellationToken ct);
}
