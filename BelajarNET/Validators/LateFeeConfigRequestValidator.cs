using BelajarNET.Models.DTOs.Finance;
using FluentValidation;

namespace BelajarNET.Validators;

public class LateFeeConfigRequestValidator : AbstractValidator<LateFeeConfigRequest>
{
    public LateFeeConfigRequestValidator()
    {
        RuleFor(x => x.AcademicYearId)
            .NotEmpty().WithMessage("AcademicYearId is required");

        RuleFor(x => x.Amount)
            .GreaterThanOrEqualTo(0).WithMessage("Amount must be greater than or equal to 0");

        RuleFor(x => x.MaxFee)
            .GreaterThan(0)
            .When(x => x.MaxFee.HasValue)
            .WithMessage("MaxFee must be greater than 0");
    }
}
