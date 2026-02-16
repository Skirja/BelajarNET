using BelajarNET.Models.DTOs.Elearning;
using FluentValidation;

namespace BelajarNET.Validators;

public class SubmitAnswerRequestValidator : AbstractValidator<SubmitAnswerRequest>
{
    public SubmitAnswerRequestValidator()
    {
        RuleFor(x => x.ExamQuestionId)
            .NotEmpty()
            .WithMessage("ExamQuestionId harus diisi");

        RuleFor(x => x.SelectedOption)
            .Must(x => string.IsNullOrEmpty(x) || new[] { "A", "B", "C", "D", "E" }.Contains(x))
            .WithMessage("Jawaban harus A, B, C, D, atau E");

        RuleFor(x => x.EssayAnswer)
            .MaximumLength(10000)
            .WithMessage("Jawaban esai maksimal 10000 karakter");
    }
}
