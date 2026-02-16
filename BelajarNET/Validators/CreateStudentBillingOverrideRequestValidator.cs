using BelajarNET.Models.DTOs.Finance;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateStudentBillingOverrideRequestValidator : AbstractValidator<CreateStudentBillingOverrideRequest>
{
    public CreateStudentBillingOverrideRequestValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage("StudentId is required");

        RuleFor(x => x.BillingTemplateId)
            .NotEmpty().WithMessage("BillingTemplateId is required");

        RuleFor(x => x.CustomAmount)
            .GreaterThanOrEqualTo(0).WithMessage("CustomAmount must be greater than or equal to 0");

        RuleFor(x => x.Reason)
            .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters");
    }
}
