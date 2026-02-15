using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Academic;

public record SemesterResponse
{
    public Guid Id { get; init; }
    public Guid AcademicYearId { get; init; }
    public required string AcademicYearName { get; init; }
    public SemesterType Type { get; init; }
    public required string TypeName { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    public bool IsActive { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
