namespace BelajarNET.Models.DTOs.Academic;

public record CreateClassRoomRequest
{
    public required string Name { get; init; }
    public int GradeLevel { get; init; }
    public string? RoomLocation { get; init; }
    public int Capacity { get; init; }
    public Guid AcademicYearId { get; init; }
    public Guid? HomeroomTeacherId { get; init; }
}
