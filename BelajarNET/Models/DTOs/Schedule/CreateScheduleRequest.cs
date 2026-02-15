namespace BelajarNET.Models.DTOs.Schedule;

public record CreateScheduleRequest
{
    public Guid AcademicYearId { get; init; }
    public Guid SemesterId { get; init; }
    public Guid ClassRoomId { get; init; }
    public Guid SubjectId { get; init; }
    public Guid TeacherId { get; init; }
    public DayOfWeek DayOfWeek { get; init; }
    public TimeOnly StartTime { get; init; }
    public TimeOnly EndTime { get; init; }
}
