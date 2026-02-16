using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Models.Common;

namespace BelajarNET.Services.Interfaces;

public interface IBillingTypeService
{
    Task<PagedResult<BillingTypeResponse>> GetAllAsync(int page, int pageSize, string? search, CancellationToken ct);
    Task<BillingTypeResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<BillingTypeResponse> CreateAsync(CreateBillingTypeRequest request, CancellationToken ct);
    Task<BillingTypeResponse> UpdateAsync(Guid id, UpdateBillingTypeRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
