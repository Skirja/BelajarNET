namespace BelajarNET.Models.DTOs.Extracurricular;

public record CreateExtracurricularRequest
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public Guid? SupervisorTeacherId { get; init; }
    public required Guid AcademicYearId { get; init; }
}
