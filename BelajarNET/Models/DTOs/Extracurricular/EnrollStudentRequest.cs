namespace BelajarNET.Models.DTOs.Extracurricular;

public record EnrollStudentRequest
{
    public required Guid StudentId { get; init; }
    public required Guid ExtracurricularId { get; init; }
    public required Guid SemesterId { get; init; }
}
