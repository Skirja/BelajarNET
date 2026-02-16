namespace BelajarNET.Models.DTOs.Grading;

public record UpdateGradeRequest
{
    public required decimal Score { get; init; }
}
