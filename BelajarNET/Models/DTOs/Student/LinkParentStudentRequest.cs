namespace BelajarNET.Models.DTOs.Student;

public record LinkParentStudentRequest
{
    public required Guid ParentUserId { get; init; }
    public required Guid StudentId { get; init; }
}
