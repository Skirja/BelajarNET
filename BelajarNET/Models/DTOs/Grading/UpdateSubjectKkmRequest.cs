namespace BelajarNET.Models.DTOs.Grading;

public record UpdateSubjectKkmRequest
{
    public required decimal KkmValue { get; init; }
}
