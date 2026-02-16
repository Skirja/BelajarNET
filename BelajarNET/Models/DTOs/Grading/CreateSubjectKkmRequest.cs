namespace BelajarNET.Models.DTOs.Grading;

public record CreateSubjectKkmRequest
{
    public required Guid SubjectId { get; init; }
    public required Guid AcademicYearId { get; init; }
    public required decimal KkmValue { get; init; }
}
