namespace BelajarNET.Models.DTOs.Academic;

public record UpdateActiveDaysRequest
{
    public Guid AcademicYearId { get; init; }
    public required List<DayOfWeek> ActiveDays { get; init; }
}
