using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Elearning;

public record ExamResponse
{
    public Guid Id { get; init; }
    public Guid SubjectId { get; init; }
    public string SubjectName { get; init; } = string.Empty;
    public Guid TeacherId { get; init; }
    public string TeacherName { get; init; } = string.Empty;
    public Guid ClassRoomId { get; init; }
    public string ClassRoomName { get; init; } = string.Empty;
    public Guid SemesterId { get; init; }
    public string SemesterName { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public ExamType ExamType { get; init; }
    public int DurationMinutes { get; init; }
    public DateTimeOffset StartTime { get; init; }
    public DateTimeOffset EndTime { get; init; }
    public bool ShuffleQuestions { get; init; }
    public bool ShuffleOptions { get; init; }
    public bool IsActive { get; init; }
    public int TotalQuestions { get; init; }
    public decimal TotalPoints { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
