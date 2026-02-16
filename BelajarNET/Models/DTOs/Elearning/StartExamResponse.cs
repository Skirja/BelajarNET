using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Elearning;

public record StartExamResponse
{
    public Guid SessionId { get; init; }
    public string Token { get; init; } = string.Empty;
    public Guid ExamId { get; init; }
    public string ExamTitle { get; init; } = string.Empty;
    public int DurationMinutes { get; init; }
    public DateTimeOffset StartedAt { get; init; }
    public DateTimeOffset MustSubmitBefore { get; init; }
    public List<ExamSessionQuestion> Questions { get; init; } = new();
}

public record ExamSessionQuestion
{
    public Guid ExamQuestionId { get; init; }
    public int DisplayOrder { get; init; }
    public QuestionType QuestionType { get; init; }
    public string QuestionText { get; init; } = string.Empty;
    public string? QuestionImagePath { get; init; }
    public List<ExamOption>? Options { get; set; }
    public decimal Points { get; init; }
}

public record ExamOption
{
    public string Label { get; init; } = string.Empty;
    public string Text { get; init; } = string.Empty;
}
