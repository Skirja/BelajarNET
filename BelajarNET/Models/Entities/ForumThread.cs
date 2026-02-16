namespace BelajarNET.Models.Entities;

public class ForumThread : BaseEntity
{
    public Guid SubjectId { get; set; }
    public Guid ClassRoomId { get; set; }
    public Guid SemesterId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public Guid AuthorUserId { get; set; }
    public bool IsPinned { get; set; }
    public bool IsLocked { get; set; }

    // Navigation properties
    public Subject Subject { get; set; } = null!;
    public ClassRoom ClassRoom { get; set; } = null!;
    public Semester Semester { get; set; } = null!;
    public ApplicationUser AuthorUser { get; set; } = null!;
    public ICollection<ForumReply> Replies { get; set; } = new List<ForumReply>();
}
