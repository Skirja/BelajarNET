namespace BelajarNET.Models.DTOs.Teacher;

public record AssignSubjectsRequest
{
    public Guid TeacherId { get; init; }
    public required List<Guid> SubjectIds { get; init; }
}
