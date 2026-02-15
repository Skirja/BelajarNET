namespace BelajarNET.Models.DTOs.Extracurricular;

public record UpdateExtracurricularGradeRequest
{
    public required string Grade { get; init; }
    public string? Description { get; init; }
}
