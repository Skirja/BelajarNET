namespace BelajarNET.Models.DTOs.Elearning;

public record CreateForumReplyRequest
{
    public string Content { get; init; } = string.Empty;
}
