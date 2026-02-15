namespace BelajarNET.Models.DTOs.Extracurricular;

public record ExtracurricularResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public Guid? SupervisorTeacherId { get; init; }
    public string? SupervisorTeacherName { get; init; }
    public Guid AcademicYearId { get; init; }
    public string AcademicYearName { get; init; } = string.Empty;
    public int EnrolledCount { get; init; }
}
