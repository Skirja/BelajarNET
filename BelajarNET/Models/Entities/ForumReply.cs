namespace BelajarNET.Models.Entities;

public class ForumReply : BaseEntity
{
    public Guid ForumThreadId { get; set; }
    public string Content { get; set; } = string.Empty;
    public Guid AuthorUserId { get; set; }

    // Navigation properties
    public ForumThread ForumThread { get; set; } = null!;
    public ApplicationUser AuthorUser { get; set; } = null!;
}
