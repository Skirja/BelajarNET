namespace BelajarNET.Models.DTOs.Academic;

public record UpdateSubjectRequest
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public Guid CurriculumId { get; init; }
    public string? Description { get; init; }
}
