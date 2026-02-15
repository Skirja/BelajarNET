namespace BelajarNET.Models.DTOs.Academic;

public record UpdateClassRoomRequest
{
    public required string Name { get; init; }
    public int GradeLevel { get; init; }
    public string? RoomLocation { get; init; }
    public int Capacity { get; init; }
    public Guid? HomeroomTeacherId { get; init; }
}
