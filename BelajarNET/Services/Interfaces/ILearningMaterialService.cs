using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Elearning;

namespace BelajarNET.Services.Interfaces;

public interface ILearningMaterialService
{
    Task<PagedResult<LearningMaterialResponse>> GetAllAsync(
        int page,
        int pageSize,
        Guid? subjectId,
        Guid? classRoomId,
        Guid? semesterId,
        string? search,
        CancellationToken ct);

    Task<LearningMaterialResponse?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<LearningMaterialResponse> CreateAsync(
        CreateLearningMaterialRequest request,
        IFormFile? file,
        Guid teacherId,
        CancellationToken ct);

    Task<LearningMaterialResponse> UpdateAsync(
        Guid id,
        UpdateLearningMaterialRequest request,
        Guid teacherId,
        CancellationToken ct);

    Task DeleteAsync(Guid id, Guid teacherId, bool isAdmin, CancellationToken ct);
}
