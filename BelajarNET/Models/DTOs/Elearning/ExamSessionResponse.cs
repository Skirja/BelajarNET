namespace BelajarNET.Models.DTOs.Elearning;

public record ExamSessionResponse
{
    public Guid Id { get; init; }
    public Guid ExamId { get; init; }
    public string ExamTitle { get; init; } = string.Empty;
    public Guid StudentId { get; init; }
    public string StudentName { get; init; } = string.Empty;
    public string StudentNis { get; init; } = string.Empty;
    public DateTimeOffset? StartedAt { get; init; }
    public DateTimeOffset? SubmittedAt { get; init; }
    public bool IsAutoSubmitted { get; init; }
    public decimal? TotalScore { get; init; }
    public int TotalAnswered { get; init; }
    public int TotalQuestions { get; init; }
}
