using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Grading;

namespace BelajarNET.Services.Interfaces;

public interface IGradeComponentService
{
    Task<PagedResult<GradeComponentResponse>> GetAllAsync(
        Guid? subjectId,
        Guid? semesterId,
        int page,
        int pageSize,
        CancellationToken ct);

    Task<GradeComponentResponse?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<GradeComponentResponse> CreateAsync(CreateGradeComponentRequest request, CancellationToken ct);

    Task<GradeComponentResponse> UpdateAsync(Guid id, UpdateGradeComponentRequest request, CancellationToken ct);

    Task DeleteAsync(Guid id, CancellationToken ct);

    Task<decimal> GetTotalWeightAsync(Guid subjectId, Guid semesterId, CancellationToken ct);
}
