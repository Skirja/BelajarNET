namespace BelajarNET.Models.DTOs.Cms;

public record NewsCategoryResponse
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Slug { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
