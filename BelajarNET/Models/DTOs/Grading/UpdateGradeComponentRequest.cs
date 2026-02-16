namespace BelajarNET.Models.DTOs.Grading;

public record UpdateGradeComponentRequest
{
    public required string Name { get; init; }
    public required decimal Weight { get; init; }
}
