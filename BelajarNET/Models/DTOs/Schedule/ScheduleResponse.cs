namespace BelajarNET.Models.DTOs.Schedule;

public record ScheduleResponse
{
    public Guid Id { get; init; }
    public Guid AcademicYearId { get; init; }
    public required string AcademicYearName { get; init; }
    public Guid SemesterId { get; init; }
    public required string SemesterName { get; init; }
    public Guid ClassRoomId { get; init; }
    public required string ClassRoomName { get; init; }
    public Guid SubjectId { get; init; }
    public required string SubjectCode { get; init; }
    public required string SubjectName { get; init; }
    public Guid TeacherId { get; init; }
    public required string TeacherName { get; init; }
    public DayOfWeek DayOfWeek { get; init; }
    public required string DayName { get; init; }
    public TimeOnly StartTime { get; init; }
    public TimeOnly EndTime { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
