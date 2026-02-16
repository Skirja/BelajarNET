namespace BelajarNET.Models.DTOs.Elearning;

public record CreateForumThreadRequest
{
    public Guid SubjectId { get; init; }
    public Guid ClassRoomId { get; init; }
    public Guid SemesterId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
}
