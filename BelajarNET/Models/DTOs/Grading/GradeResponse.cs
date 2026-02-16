namespace BelajarNET.Models.DTOs.Grading;

public record GradeResponse
{
    public required Guid Id { get; init; }
    public required Guid StudentId { get; init; }
    public required string StudentName { get; init; }
    public required string StudentNis { get; init; }
    public required Guid SubjectId { get; init; }
    public required string SubjectName { get; init; }
    public required Guid GradeComponentId { get; init; }
    public required string GradeComponentName { get; init; }
    public required Guid SemesterId { get; init; }
    public required string SemesterName { get; init; }
    public required decimal Score { get; init; }
}
