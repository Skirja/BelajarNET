namespace BelajarNET.Models.DTOs.Grading;

public record BatchGradeRequest
{
    public required Guid GradeComponentId { get; init; }
    public required Guid SemesterId { get; init; }
    public required List<StudentGradeItem> Grades { get; init; }
}

public record StudentGradeItem
{
    public required Guid StudentId { get; init; }
    public required decimal Score { get; init; }
}
