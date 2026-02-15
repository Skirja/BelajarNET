namespace BelajarNET.Models.DTOs.Academic;

public record UpdateCurriculumRequest
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public bool IsActive { get; init; }
}
