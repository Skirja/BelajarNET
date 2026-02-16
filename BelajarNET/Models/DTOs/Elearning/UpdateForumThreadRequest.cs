namespace BelajarNET.Models.DTOs.Elearning;

public record UpdateForumThreadRequest
{
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
}
