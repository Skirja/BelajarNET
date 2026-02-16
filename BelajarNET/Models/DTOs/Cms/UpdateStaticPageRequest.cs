namespace BelajarNET.Models.DTOs.Cms;

public record UpdateStaticPageRequest
{
    public required string Title { get; init; }
    public required string Content { get; init; }
}
