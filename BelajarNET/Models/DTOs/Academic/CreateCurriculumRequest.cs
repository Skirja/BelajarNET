namespace BelajarNET.Models.DTOs.Academic;

public record CreateCurriculumRequest
{
    public required string Name { get; init; }
    public string? Description { get; init; }
}
