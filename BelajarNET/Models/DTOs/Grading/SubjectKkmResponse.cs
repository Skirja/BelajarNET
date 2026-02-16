namespace BelajarNET.Models.DTOs.Grading;

public record SubjectKkmResponse
{
    public required Guid Id { get; init; }
    public required Guid SubjectId { get; init; }
    public required string SubjectName { get; init; }
    public required Guid AcademicYearId { get; init; }
    public required string AcademicYearName { get; init; }
    public required decimal KkmValue { get; init; }
}
