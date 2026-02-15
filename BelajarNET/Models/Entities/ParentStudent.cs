namespace BelajarNET.Models.Entities;

public class ParentStudent
{
    public required Guid ParentUserId { get; set; }
    public required Guid StudentId { get; set; }

    // Navigation properties
    public ApplicationUser? ParentUser { get; set; }
    public Student? Student { get; set; }
}
