using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Academic;

public record CreateSemesterRequest
{
    public Guid AcademicYearId { get; init; }
    public SemesterType Type { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
}
