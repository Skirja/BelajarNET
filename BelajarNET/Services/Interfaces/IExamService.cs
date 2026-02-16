using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Elearning;

namespace BelajarNET.Services.Interfaces;

public interface IExamService
{
    Task<PagedResult<ExamResponse>> GetAllAsync(
        int page,
        int pageSize,
        Guid? teacherId,
        Guid? classRoomId,
        Guid? subjectId,
        bool? isActive,
        CancellationToken ct);

    Task<ExamResponse?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<ExamDetailResponse?> GetDetailAsync(Guid id, CancellationToken ct);

    Task<ExamResponse> CreateAsync(CreateExamRequest request, Guid teacherId, CancellationToken ct);

    Task<ExamResponse> UpdateAsync(Guid id, UpdateExamRequest request, Guid teacherId, CancellationToken ct);

    Task DeleteAsync(Guid id, Guid teacherId, CancellationToken ct);

    Task<ExamResponse> ActivateAsync(Guid id, Guid teacherId, CancellationToken ct);

    Task<ExamResponse> DeactivateAsync(Guid id, Guid teacherId, CancellationToken ct);
}
