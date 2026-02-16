using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Models.Common;

namespace BelajarNET.Services.Interfaces;

public interface IBillingTemplateService
{
    Task<PagedResult<BillingTemplateResponse>> GetAllAsync(int page, int pageSize, Guid? academicYearId, Guid? billingTypeId, int? gradeLevel, CancellationToken ct);
    Task<BillingTemplateResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<BillingTemplateResponse> CreateAsync(CreateBillingTemplateRequest request, CancellationToken ct);
    Task<BillingTemplateResponse> UpdateAsync(Guid id, UpdateBillingTemplateRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
