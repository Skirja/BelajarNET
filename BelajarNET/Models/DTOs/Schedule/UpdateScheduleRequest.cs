namespace BelajarNET.Models.DTOs.Schedule;

public record UpdateScheduleRequest
{
    public Guid SubjectId { get; init; }
    public Guid TeacherId { get; init; }
    public DayOfWeek DayOfWeek { get; init; }
    public TimeOnly StartTime { get; init; }
    public TimeOnly EndTime { get; init; }
}
