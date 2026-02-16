using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Elearning;

public record QuestionBankResponse
{
    public Guid Id { get; init; }
    public Guid SubjectId { get; init; }
    public string SubjectName { get; init; } = string.Empty;
    public Guid CreatedByTeacherId { get; init; }
    public string CreatedByTeacherName { get; init; } = string.Empty;
    public QuestionType QuestionType { get; init; }
    public string QuestionText { get; init; } = string.Empty;
    public string? QuestionImagePath { get; init; }
    public string? OptionA { get; init; }
    public string? OptionB { get; init; }
    public string? OptionC { get; init; }
    public string? OptionD { get; init; }
    public string? OptionE { get; init; }
    public string? CorrectAnswer { get; init; }
    public decimal Points { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
