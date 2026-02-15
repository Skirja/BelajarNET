namespace BelajarNET.Models.DTOs.Academic;

public record UpdateAcademicYearRequest
{
    public required string Name { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
}
