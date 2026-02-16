using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Grading;

namespace BelajarNET.Services.Interfaces;

public interface ISubjectKkmService
{
    Task<PagedResult<SubjectKkmResponse>> GetAllAsync(
        Guid? subjectId,
        Guid? academicYearId,
        int page,
        int pageSize,
        CancellationToken ct);

    Task<SubjectKkmResponse?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<decimal?> GetKkmValueAsync(Guid subjectId, Guid academicYearId, CancellationToken ct);

    Task<SubjectKkmResponse> CreateAsync(CreateSubjectKkmRequest request, CancellationToken ct);

    Task<SubjectKkmResponse> UpdateAsync(Guid id, UpdateSubjectKkmRequest request, CancellationToken ct);

    Task DeleteAsync(Guid id, CancellationToken ct);
}
