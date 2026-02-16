using BelajarNET.Models.DTOs.Elearning;
using FluentValidation;

namespace BelajarNET.Validators;

public class GradeEssayRequestValidator : AbstractValidator<GradeEssayRequest>
{
    public GradeEssayRequestValidator()
    {
        RuleFor(x => x.ExamAnswerId)
            .NotEmpty()
            .WithMessage("ExamAnswerId harus diisi");

        RuleFor(x => x.Score)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Nilai harus minimal 0");
    }
}
