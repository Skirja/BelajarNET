using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Cms;

public record NewsResponse
{
    public Guid Id { get; init; }
    public Guid CategoryId { get; init; }
    public required string CategoryName { get; init; }
    public required string Title { get; init; }
    public required string Slug { get; init; }
    public required string Content { get; init; }
    public string? FeaturedImagePath { get; init; }
    public ContentStatus Status { get; init; }
    public DateTimeOffset? PublishedAt { get; init; }
    public Guid AuthorUserId { get; init; }
    public required string AuthorName { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
