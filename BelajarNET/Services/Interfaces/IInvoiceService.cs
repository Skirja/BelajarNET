using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Models.Common;
using BelajarNET.Models.Enums;

namespace BelajarNET.Services.Interfaces;

public interface IInvoiceService
{
    Task<PagedResult<InvoiceResponse>> GetAllAsync(int page, int pageSize, Guid? studentId, Guid? billingTypeId, InvoiceStatus? status, int? month, int? year, CancellationToken ct);
    Task<InvoiceDetailResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<InvoiceResponse> CreateAsync(CreateInvoiceRequest request, CancellationToken ct);
    Task GenerateMonthlyInvoicesAsync(CancellationToken ct);
    Task UpdateOverdueInvoicesAsync(CancellationToken ct);
    Task<List<InvoiceResponse>> GetStudentInvoicesAsync(Guid studentId, Guid? academicYearId, CancellationToken ct);
}
