namespace BelajarNET.Models.DTOs.Cms;

public record UpdateSliderRequest
{
    public required string Title { get; init; }
    public string? Subtitle { get; init; }
    public string? LinkUrl { get; init; }
    public int OrderIndex { get; init; }
    public bool IsActive { get; init; }
}
