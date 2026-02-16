using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Elearning;

public record CreateQuestionRequest
{
    public Guid SubjectId { get; init; }
    public QuestionType QuestionType { get; init; }
    public string QuestionText { get; init; } = string.Empty;
    public string? OptionA { get; init; }
    public string? OptionB { get; init; }
    public string? OptionC { get; init; }
    public string? OptionD { get; init; }
    public string? OptionE { get; init; }
    public string? CorrectAnswer { get; init; }
    public decimal Points { get; init; }
}
