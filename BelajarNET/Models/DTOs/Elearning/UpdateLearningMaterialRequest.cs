namespace BelajarNET.Models.DTOs.Elearning;

public record UpdateLearningMaterialRequest
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? ExternalUrl { get; init; }
}
