namespace BelajarNET.Models.DTOs.Cms;

public record UpdateNewsCategoryRequest
{
    public required string Name { get; init; }
    public required string Slug { get; init; }
}
