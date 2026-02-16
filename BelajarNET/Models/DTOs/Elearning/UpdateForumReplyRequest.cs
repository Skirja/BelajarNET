namespace BelajarNET.Models.DTOs.Elearning;

public record UpdateForumReplyRequest
{
    public string Content { get; init; } = string.Empty;
}
