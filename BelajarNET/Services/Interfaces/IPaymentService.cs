using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Models.Common;

namespace BelajarNET.Services.Interfaces;

public interface IPaymentService
{
    Task<PagedResult<PaymentResponse>> GetAllAsync(int page, int pageSize, Guid? invoiceId, DateTimeOffset? fromDate, DateTimeOffset? toDate, CancellationToken ct);
    Task<PaymentResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<PaymentResponse> CreateAsync(CreatePaymentRequest request, CancellationToken ct);
}
