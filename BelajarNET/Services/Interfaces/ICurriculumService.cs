using BelajarNET.Models.DTOs.Academic;
using BelajarNET.Models.DTOs.Common;

namespace BelajarNET.Services.Interfaces;

public interface ICurriculumService
{
    Task<PagedResult<CurriculumResponse>> GetAllAsync(int page, int pageSize, string? search, bool? isActive, CancellationToken ct);
    Task<CurriculumResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<CurriculumResponse> CreateAsync(CreateCurriculumRequest request, CancellationToken ct);
    Task<CurriculumResponse> UpdateAsync(Guid id, UpdateCurriculumRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
