namespace BelajarNET.Models.DTOs.Student;

public record AssignClassRequest
{
    public required Guid StudentId { get; init; }
    public required Guid ClassRoomId { get; init; }
    public required Guid AcademicYearId { get; init; }
    public required Guid SemesterId { get; init; }
}
