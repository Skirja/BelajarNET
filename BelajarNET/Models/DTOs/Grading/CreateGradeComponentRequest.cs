namespace BelajarNET.Models.DTOs.Grading;

public record CreateGradeComponentRequest
{
    public required Guid SubjectId { get; init; }
    public required Guid SemesterId { get; init; }
    public required string Name { get; init; }
    public required decimal Weight { get; init; }
}
