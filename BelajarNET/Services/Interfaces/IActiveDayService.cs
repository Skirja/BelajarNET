using BelajarNET.Models.DTOs.Academic;

namespace BelajarNET.Services.Interfaces;

public interface IActiveDayService
{
    Task<List<ActiveDayResponse>> GetByAcademicYearAsync(Guid academicYearId, CancellationToken ct);
    Task<List<ActiveDayResponse>> UpdateActiveDaysAsync(UpdateActiveDaysRequest request, CancellationToken ct);
}
