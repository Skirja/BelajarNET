using BelajarNET.Models.DTOs.Grading;

namespace BelajarNET.Services.Interfaces;

public interface IReportCardService
{
    Task<ReportCardResponse> GenerateReportCardAsync(Guid studentId, Guid semesterId, CancellationToken ct);

    Task<List<ReportCardResponse>> GenerateClassReportCardsAsync(Guid classRoomId, Guid semesterId, CancellationToken ct);
}
