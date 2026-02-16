using BelajarNET.Models.DTOs.Finance;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateBillingTemplateRequestValidator : AbstractValidator<CreateBillingTemplateRequest>
{
    public CreateBillingTemplateRequestValidator()
    {
        RuleFor(x => x.BillingTypeId)
            .NotEmpty().WithMessage("BillingTypeId is required");

        RuleFor(x => x.AcademicYearId)
            .NotEmpty().WithMessage("AcademicYearId is required");

        RuleFor(x => x.GradeLevel)
            .InclusiveBetween(7, 9)
            .When(x => x.GradeLevel.HasValue)
            .WithMessage("GradeLevel must be 7, 8, or 9");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than 0");

        RuleFor(x => x.DueDay)
            .InclusiveBetween(1, 28)
            .When(x => x.DueDay.HasValue)
            .WithMessage("DueDay must be between 1 and 28");
    }
}
