using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Grading;

public record SpiritualSocialGradeResponse
{
    public required Guid Id { get; init; }
    public required Guid StudentId { get; init; }
    public required string StudentName { get; init; }
    public required string StudentNis { get; init; }
    public required Guid SemesterId { get; init; }
    public required string SemesterName { get; init; }
    public required AttitudeType Type { get; init; }
    public required string TypeName { get; init; }
    public required string Grade { get; init; }
    public string? Description { get; init; }
}
