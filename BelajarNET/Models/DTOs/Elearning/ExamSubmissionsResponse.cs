namespace BelajarNET.Models.DTOs.Elearning;

public record ExamSubmissionsResponse
{
    public Guid ExamId { get; init; }
    public string ExamTitle { get; init; } = string.Empty;
    public List<EssayQuestionDto> EssayQuestions { get; init; } = [];
    public List<ExamSubmissionDto> Submissions { get; init; } = [];
    public int TotalStudents { get; init; }
    public int SubmittedCount { get; init; }
    public int GradedCount { get; init; }
}

public record EssayQuestionDto
{
    public Guid Id { get; init; }
    public string Text { get; init; } = string.Empty;
    public decimal Points { get; init; }
}

public record ExamSubmissionDto
{
    public Guid SessionId { get; init; }
    public Guid StudentId { get; init; }
    public string StudentName { get; init; } = string.Empty;
    public string StudentNis { get; init; } = string.Empty;
    public DateTimeOffset? SubmittedAt { get; init; }
    public decimal? TotalScore { get; init; }
    public List<EssayAnswerDto> EssayAnswers { get; init; } = [];
}

public record EssayAnswerDto
{
    public Guid AnswerId { get; init; }
    public Guid QuestionId { get; init; }
    public string QuestionText { get; init; } = string.Empty;
    public decimal MaxPoints { get; init; }
    public string? EssayAnswer { get; init; }
    public decimal? Score { get; init; }
    public bool IsGraded { get; init; }
}
