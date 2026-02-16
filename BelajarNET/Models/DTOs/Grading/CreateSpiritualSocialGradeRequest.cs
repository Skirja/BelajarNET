using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Grading;

public record CreateSpiritualSocialGradeRequest
{
    public required Guid StudentId { get; init; }
    public required Guid SemesterId { get; init; }
    public required AttitudeType Type { get; init; }
    public required string Grade { get; init; }
    public string? Description { get; init; }
}
