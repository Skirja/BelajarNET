using BelajarNET.Models.DTOs.Academic;
using BelajarNET.Models.DTOs.Common;

namespace BelajarNET.Services.Interfaces;

public interface IAcademicYearService
{
    Task<PagedResult<AcademicYearResponse>> GetAllAsync(int page, int pageSize, string? search, CancellationToken ct);
    Task<AcademicYearResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<AcademicYearResponse> CreateAsync(CreateAcademicYearRequest request, CancellationToken ct);
    Task<AcademicYearResponse> UpdateAsync(Guid id, UpdateAcademicYearRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
    Task<AcademicYearResponse> SetActiveAsync(Guid id, CancellationToken ct);
    Task<AcademicYearResponse?> GetActiveAsync(CancellationToken ct);
}
