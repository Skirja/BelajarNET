namespace BelajarNET.Models.DTOs.Academic;

public record ClassRoomResponse
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public int GradeLevel { get; init; }
    public string? RoomLocation { get; init; }
    public int Capacity { get; init; }
    public Guid AcademicYearId { get; init; }
    public required string AcademicYearName { get; init; }
    public Guid? HomeroomTeacherId { get; init; }
    public string? HomeroomTeacherName { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
