using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Elearning;

public record ExamDetailResponse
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
    public List<ExamQuestionItem> Questions { get; init; } = new();
    public DateTimeOffset CreatedAt { get; init; }
}

public record ExamQuestionItem
{
    public Guid ExamQuestionId { get; init; }
    public Guid QuestionBankItemId { get; init; }
    public int OrderIndex { get; init; }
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
}
