namespace BelajarNET.Models.DTOs.Elearning;

public record SubmitAnswerRequest
{
    public Guid ExamQuestionId { get; init; }
    public string? SelectedOption { get; init; }
    public string? EssayAnswer { get; init; }
}
