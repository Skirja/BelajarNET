using BelajarNET.Models.DTOs.Finance;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateInvoiceRequestValidator : AbstractValidator<CreateInvoiceRequest>
{
    public CreateInvoiceRequestValidator()
    {
        RuleFor(x => x.StudentId)
            .NotEmpty().WithMessage("StudentId is required");

        RuleFor(x => x.BillingTypeId)
            .NotEmpty().WithMessage("BillingTypeId is required");

        RuleFor(x => x.AcademicYearId)
            .NotEmpty().WithMessage("AcademicYearId is required");

        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12)
            .When(x => x.Month.HasValue)
            .WithMessage("Month must be between 1 and 12");

        RuleFor(x => x.Year)
            .GreaterThan(2000).WithMessage("Year must be greater than 2000")
            .LessThanOrEqualTo(2100).WithMessage("Year must be less than or equal to 2100");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be greater than 0");

        RuleFor(x => x.DueDate)
            .NotEmpty().WithMessage("DueDate is required");
    }
}
