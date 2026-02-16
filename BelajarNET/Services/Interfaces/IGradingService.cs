using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Grading;

namespace BelajarNET.Services.Interfaces;

public interface IGradingService
{
    Task<PagedResult<GradeResponse>> GetAllAsync(
        Guid? studentId,
        Guid? subjectId,
        Guid? gradeComponentId,
        Guid? semesterId,
        int page,
        int pageSize,
        CancellationToken ct);

    Task<GradeResponse?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<List<GradeResponse>> BatchCreateOrUpdateAsync(BatchGradeRequest request, CancellationToken ct);

    Task<GradeResponse> UpdateAsync(Guid id, UpdateGradeRequest request, CancellationToken ct);

    Task DeleteAsync(Guid id, CancellationToken ct);

    Task<PagedResult<SpiritualSocialGradeResponse>> GetSpiritualSocialGradesAsync(
        Guid? studentId,
        Guid? semesterId,
        int page,
        int pageSize,
        CancellationToken ct);

    Task<SpiritualSocialGradeResponse?> GetSpiritualSocialGradeByIdAsync(Guid id, CancellationToken ct);

    Task<SpiritualSocialGradeResponse> CreateSpiritualSocialGradeAsync(
        CreateSpiritualSocialGradeRequest request,
        CancellationToken ct);

    Task<SpiritualSocialGradeResponse> UpdateSpiritualSocialGradeAsync(
        Guid id,
        UpdateSpiritualSocialGradeRequest request,
        CancellationToken ct);

    Task DeleteSpiritualSocialGradeAsync(Guid id, CancellationToken ct);
}
