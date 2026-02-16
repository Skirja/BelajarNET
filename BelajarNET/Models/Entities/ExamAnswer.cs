namespace BelajarNET.Models.Entities;

public class ExamAnswer
{
    public Guid Id { get; set; }
    public Guid ExamSessionId { get; set; }
    public Guid ExamQuestionId { get; set; }
    public string? SelectedOption { get; set; }
    public string? EssayAnswer { get; set; }
    public bool? IsCorrect { get; set; }
    public decimal? Score { get; set; }
    public Guid? GradedByTeacherId { get; set; }
    public DateTimeOffset? GradedAt { get; set; }

    // Navigation properties
    public ExamSession ExamSession { get; set; } = null!;
    public ExamQuestion ExamQuestion { get; set; } = null!;
    public Teacher? GradedByTeacher { get; set; }
}
