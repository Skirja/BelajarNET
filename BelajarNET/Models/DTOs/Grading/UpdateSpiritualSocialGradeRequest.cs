namespace BelajarNET.Models.DTOs.Grading;

public record UpdateSpiritualSocialGradeRequest
{
    public required string Grade { get; init; }
    public string? Description { get; init; }
}
