using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Elearning;

public record LearningMaterialResponse
{
    public Guid Id { get; init; }
    public Guid SubjectId { get; init; }
    public string SubjectName { get; init; } = string.Empty;
    public Guid TeacherId { get; init; }
    public string TeacherName { get; init; } = string.Empty;
    public Guid ClassRoomId { get; init; }
    public string ClassRoomName { get; init; } = string.Empty;
    public Guid SemesterId { get; init; }
    public string SemesterName { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public MaterialType MaterialType { get; init; }
    public string? FilePath { get; init; }
    public string? FileName { get; init; }
    public string? ExternalUrl { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
