namespace BelajarNET.Models.DTOs.Elearning;

public record ForumReplyResponse
{
    public Guid Id { get; init; }
    public string Content { get; init; } = string.Empty;
    public Guid AuthorUserId { get; init; }
    public string AuthorName { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
}
