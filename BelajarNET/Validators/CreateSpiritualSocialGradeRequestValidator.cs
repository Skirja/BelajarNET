using BelajarNET.Models.DTOs.Grading;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateSpiritualSocialGradeRequestValidator : AbstractValidator<CreateSpiritualSocialGradeRequest>
{
    private static readonly string[] ValidGrades = ["SB", "B", "C", "K"];

    public CreateSpiritualSocialGradeRequestValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty()
            .WithMessage("StudentId is required");

        RuleFor(x => x.SemesterId)
            .NotEmpty()
            .WithMessage("SemesterId is required");

        RuleFor(x => x.Type)
            .IsInEnum()
            .WithMessage("Invalid attitude type");

        RuleFor(x => x.Grade)
            .NotEmpty()
            .WithMessage("Grade is required")
            .Must(grade => ValidGrades.Contains(grade.ToUpper()))
            .WithMessage("Grade must be one of: SB, B, C, K");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Description must not exceed 1000 characters");
    }
}
