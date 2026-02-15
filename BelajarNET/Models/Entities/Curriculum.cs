namespace BelajarNET.Models.Entities;

public class Curriculum : BaseEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }

    // Navigation properties
    public ICollection<Subject> Subjects { get; set; } = [];
}
