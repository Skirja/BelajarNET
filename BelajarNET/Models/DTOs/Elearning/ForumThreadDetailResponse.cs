namespace BelajarNET.Models.DTOs.Elearning;

public record ForumThreadDetailResponse
{
    public Guid Id { get; init; }
    public Guid SubjectId { get; init; }
    public string SubjectName { get; init; } = string.Empty;
    public Guid ClassRoomId { get; init; }
    public string ClassRoomName { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public Guid AuthorUserId { get; init; }
    public string AuthorName { get; init; } = string.Empty;
    public bool IsPinned { get; init; }
    public bool IsLocked { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public List<ForumReplyResponse> Replies { get; init; } = new();
}
