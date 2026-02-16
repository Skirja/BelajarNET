namespace BelajarNET.Models.DTOs.Elearning;

public record GradeEssayRequest
{
    public Guid ExamAnswerId { get; init; }
    public decimal Score { get; init; }
}
