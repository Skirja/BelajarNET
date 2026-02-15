namespace BelajarNET.Models.DTOs.Academic;

public record ActiveDayResponse
{
    public Guid Id { get; init; }
    public Guid AcademicYearId { get; init; }
    public DayOfWeek DayOfWeek { get; init; }
    public required string DayName { get; init; }
    public bool IsActive { get; init; }
}
