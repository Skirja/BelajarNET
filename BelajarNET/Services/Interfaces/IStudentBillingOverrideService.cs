using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Models.Common;

namespace BelajarNET.Services.Interfaces;

public interface IStudentBillingOverrideService
{
    Task<PagedResult<StudentBillingOverrideResponse>> GetAllAsync(int page, int pageSize, Guid? studentId, Guid? billingTemplateId, CancellationToken ct);
    Task<StudentBillingOverrideResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<StudentBillingOverrideResponse> CreateAsync(CreateStudentBillingOverrideRequest request, CancellationToken ct);
    Task<StudentBillingOverrideResponse> UpdateAsync(Guid id, UpdateStudentBillingOverrideRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
