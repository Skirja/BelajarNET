namespace BelajarNET.Models.DTOs.Cms;

public record StaticPageResponse
{
    public Guid Id { get; init; }
    public required string Slug { get; init; }
    public required string Title { get; init; }
    public required string Content { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
}
