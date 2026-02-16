using BelajarNET.Models.DTOs.Finance;

namespace BelajarNET.Services.Interfaces;

public interface ILateFeeConfigService
{
    Task<LateFeeConfigResponse?> GetByAcademicYearAsync(Guid academicYearId, CancellationToken ct);
    Task<LateFeeConfigResponse> CreateOrUpdateAsync(LateFeeConfigRequest request, CancellationToken ct);
}
