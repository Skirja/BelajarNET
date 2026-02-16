using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Elearning;
using BelajarNET.Models.Enums;

namespace BelajarNET.Services.Interfaces;

public interface IQuestionBankService
{
    Task<PagedResult<QuestionBankResponse>> GetAllAsync(
        int page,
        int pageSize,
        Guid? subjectId,
        QuestionType? questionType,
        string? search,
        CancellationToken ct);

    Task<QuestionBankResponse?> GetByIdAsync(Guid id, CancellationToken ct);

    Task<QuestionBankResponse> CreateAsync(
        CreateQuestionRequest request,
        IFormFile? image,
        Guid teacherId,
        CancellationToken ct);

    Task<QuestionBankResponse> UpdateAsync(
        Guid id,
        UpdateQuestionRequest request,
        IFormFile? image,
        CancellationToken ct);

    Task DeleteAsync(Guid id, CancellationToken ct);
}
