using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

public class LearningMaterial : BaseEntity
{
    public Guid SubjectId { get; set; }
    public Guid TeacherId { get; set; }
    public Guid ClassRoomId { get; set; }
    public Guid SemesterId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public MaterialType MaterialType { get; set; }
    public string? FilePath { get; set; }
    public string? FileName { get; set; }
    public string? ExternalUrl { get; set; }

    // Navigation properties
    public Subject Subject { get; set; } = null!;
    public Teacher Teacher { get; set; } = null!;
    public ClassRoom ClassRoom { get; set; } = null!;
    public Semester Semester { get; set; } = null!;
}
