using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Elearning;

public record UpdateExamRequest
{
    public string Title { get; init; } = string.Empty;
    public ExamType ExamType { get; init; }
    public int DurationMinutes { get; init; }
    public DateTimeOffset StartTime { get; init; }
    public DateTimeOffset EndTime { get; init; }
    public bool ShuffleQuestions { get; init; }
    public bool ShuffleOptions { get; init; }
    public List<Guid> QuestionIds { get; init; } = new();
}
