using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Elearning;

public record CreateLearningMaterialRequest
{
    public Guid SubjectId { get; init; }
    public Guid ClassRoomId { get; init; }
    public Guid SemesterId { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public MaterialType MaterialType { get; init; }
    public string? ExternalUrl { get; init; }
}
