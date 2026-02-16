namespace BelajarNET.Models.DTOs.Grading;

public record GradeComponentResponse
{
    public required Guid Id { get; init; }
    public required Guid SubjectId { get; init; }
    public required string SubjectName { get; init; }
    public required Guid SemesterId { get; init; }
    public required string SemesterName { get; init; }
    public required string Name { get; init; }
    public required decimal Weight { get; init; }
}
