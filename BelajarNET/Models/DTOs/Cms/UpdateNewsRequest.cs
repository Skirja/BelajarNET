namespace BelajarNET.Models.DTOs.Cms;

public record UpdateNewsRequest
{
    public Guid CategoryId { get; init; }
    public required string Title { get; init; }
    public required string Slug { get; init; }
    public required string Content { get; init; }
}
