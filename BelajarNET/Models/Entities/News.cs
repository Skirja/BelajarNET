using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

public class News : BaseEntity
{
    public Guid CategoryId { get; set; }
    public required string Title { get; set; }
    public required string Slug { get; set; }
    public required string Content { get; set; }
    public string? FeaturedImagePath { get; set; }
    public ContentStatus Status { get; set; }
    public DateTimeOffset? PublishedAt { get; set; }
    public Guid AuthorUserId { get; set; }

    // Navigation properties
    public NewsCategory Category { get; set; } = null!;
    public ApplicationUser Author { get; set; } = null!;
}
