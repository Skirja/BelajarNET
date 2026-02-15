using BelajarNET.Models.DTOs.Academic;
using BelajarNET.Models.DTOs.Common;

namespace BelajarNET.Services.Interfaces;

public interface ISemesterService
{
    Task<PagedResult<SemesterResponse>> GetAllAsync(int page, int pageSize, Guid? academicYearId, CancellationToken ct);
    Task<SemesterResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<SemesterResponse> CreateAsync(CreateSemesterRequest request, CancellationToken ct);
    Task<SemesterResponse> UpdateAsync(Guid id, UpdateSemesterRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
    Task<SemesterResponse> SetActiveAsync(Guid id, CancellationToken ct);
    Task<SemesterResponse?> GetActiveAsync(CancellationToken ct);
}
