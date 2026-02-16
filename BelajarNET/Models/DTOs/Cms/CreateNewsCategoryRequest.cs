namespace BelajarNET.Models.DTOs.Cms;

public record CreateNewsCategoryRequest
{
    public required string Name { get; init; }
    public required string Slug { get; init; }
}
