namespace BelajarNET.Models.Entities;

public class ExamSession : BaseEntity
{
    public Guid ExamId { get; set; }
    public Guid StudentId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public bool IsAutoSubmitted { get; set; }
    public decimal? TotalScore { get; set; }
    public string? QuestionOrder { get; set; }
    public string? OptionOrders { get; set; }

    // Navigation properties
    public Exam Exam { get; set; } = null!;
    public Student Student { get; set; } = null!;
    public ICollection<ExamAnswer> ExamAnswers { get; set; } = new List<ExamAnswer>();
}
