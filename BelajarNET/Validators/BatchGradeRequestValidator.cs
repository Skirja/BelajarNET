using BelajarNET.Models.DTOs.Grading;
using FluentValidation;

namespace BelajarNET.Validators;

public class BatchGradeRequestValidator : AbstractValidator<BatchGradeRequest>
{
    public BatchGradeRequestValidator()
    {
        RuleFor(x => x.GradeComponentId)
            .NotEmpty()
            .WithMessage("GradeComponentId is required");

        RuleFor(x => x.SemesterId)
            .NotEmpty()
            .WithMessage("SemesterId is required");

        RuleFor(x => x.Grades)
            .NotEmpty()
            .WithMessage("At least one grade is required")
            .Must(grades => grades != null && grades.Count > 0)
            .WithMessage("Grades list cannot be empty");

        RuleForEach(x => x.Grades).ChildRules(grade =>
        {
            grade.RuleFor(x => x.StudentId)
                .NotEmpty()
                .WithMessage("StudentId is required");

            grade.RuleFor(x => x.Score)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Score must be greater than or equal to 0")
                .LessThanOrEqualTo(100)
                .WithMessage("Score must not exceed 100");
        });
    }
}
