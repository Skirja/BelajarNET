using BelajarNET.Models.DTOs.Grading;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateSubjectKkmRequestValidator : AbstractValidator<CreateSubjectKkmRequest>
{
    public CreateSubjectKkmRequestValidator()
    {
        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage("SubjectId is required");

        RuleFor(x => x.AcademicYearId)
            .NotEmpty()
            .WithMessage("AcademicYearId is required");

        RuleFor(x => x.KkmValue)
            .GreaterThan(0)
            .WithMessage("KKM value must be greater than 0")
            .LessThanOrEqualTo(100)
            .WithMessage("KKM value must not exceed 100");
    }
}
