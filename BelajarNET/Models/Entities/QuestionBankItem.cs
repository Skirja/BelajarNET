using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

public class QuestionBankItem : BaseEntity
{
    public Guid SubjectId { get; set; }
    public Guid CreatedByTeacherId { get; set; }
    public QuestionType QuestionType { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string? QuestionImagePath { get; set; }
    public string? OptionA { get; set; }
    public string? OptionB { get; set; }
    public string? OptionC { get; set; }
    public string? OptionD { get; set; }
    public string? OptionE { get; set; }
    public string? CorrectAnswer { get; set; }
    public decimal Points { get; set; }

    // Navigation properties
    public Subject Subject { get; set; } = null!;
    public Teacher CreatedByTeacher { get; set; } = null!;
    public ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();
}
