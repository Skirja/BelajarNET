namespace BelajarNET.Models.DTOs.Cms;

public record SliderResponse
{
    public Guid Id { get; init; }
    public required string Title { get; init; }
    public string? Subtitle { get; init; }
    public required string ImagePath { get; init; }
    public string? LinkUrl { get; init; }
    public int OrderIndex { get; init; }
    public bool IsActive { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
