namespace BelajarNET.Models.Entities;

public class ExamQuestion : BaseEntity
{
    public Guid ExamId { get; set; }
    public Guid QuestionBankItemId { get; set; }
    public int OrderIndex { get; set; }

    // Navigation properties
    public Exam Exam { get; set; } = null!;
    public QuestionBankItem QuestionBankItem { get; set; } = null!;
    public ICollection<ExamAnswer> ExamAnswers { get; set; } = new List<ExamAnswer>();
}
