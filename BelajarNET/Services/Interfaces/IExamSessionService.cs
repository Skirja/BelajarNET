using BelajarNET.Models.DTOs.Elearning;

namespace BelajarNET.Services.Interfaces;

public interface IExamSessionService
{
    Task<List<ExamResponse>> GetAvailableExamsAsync(Guid studentId, CancellationToken ct);

    Task<StartExamResponse> StartExamAsync(Guid examId, Guid studentId, CancellationToken ct);

    Task<ExamSessionResponse?> GetSessionAsync(Guid sessionId, Guid userId, bool isAdmin, CancellationToken ct);

    Task SaveAnswerAsync(Guid sessionId, SubmitAnswerRequest request, Guid studentId, CancellationToken ct);

    Task<ExamSessionResponse> SubmitExamAsync(Guid sessionId, Guid studentId, CancellationToken ct);

    Task GradeEssayAsync(Guid sessionId, GradeEssayRequest request, Guid teacherId, CancellationToken ct);

    Task<ExamSubmissionsResponse> GetSubmissionsByExamIdAsync(Guid examId, Guid teacherId, bool isAdmin, CancellationToken ct);
}
