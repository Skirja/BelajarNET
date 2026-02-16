using BelajarNET.Models.DTOs.Grading;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateGradeComponentRequestValidator : AbstractValidator<CreateGradeComponentRequest>
{
    public CreateGradeComponentRequestValidator()
    {
        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage("SubjectId is required");

        RuleFor(x => x.SemesterId)
            .NotEmpty()
            .WithMessage("SemesterId is required");

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required")
            .MaximumLength(100)
            .WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Weight)
            .GreaterThan(0)
            .WithMessage("Weight must be greater than 0")
            .LessThanOrEqualTo(100)
            .WithMessage("Weight must not exceed 100%");
    }
}
