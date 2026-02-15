using BelajarNET.Models.DTOs.Academic;
using BelajarNET.Models.DTOs.Common;

namespace BelajarNET.Services.Interfaces;

public interface ISubjectService
{
    Task<PagedResult<SubjectResponse>> GetAllAsync(int page, int pageSize, string? search, Guid? curriculumId, CancellationToken ct);
    Task<SubjectResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<SubjectResponse> CreateAsync(CreateSubjectRequest request, CancellationToken ct);
    Task<SubjectResponse> UpdateAsync(Guid id, UpdateSubjectRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
