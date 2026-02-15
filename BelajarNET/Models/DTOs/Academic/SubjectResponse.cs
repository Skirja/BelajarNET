namespace BelajarNET.Models.DTOs.Academic;

public record SubjectResponse
{
    public Guid Id { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
    public Guid CurriculumId { get; init; }
    public required string CurriculumName { get; init; }
    public string? Description { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
