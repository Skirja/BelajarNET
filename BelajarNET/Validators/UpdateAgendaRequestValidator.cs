using BelajarNET.Models.DTOs.Cms;
using FluentValidation;

namespace BelajarNET.Validators;

public class UpdateAgendaRequestValidator : AbstractValidator<UpdateAgendaRequest>
{
    public UpdateAgendaRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(300);

        RuleFor(x => x.Description)
            .MaximumLength(2000);

        RuleFor(x => x.StartDate)
            .NotEmpty();

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .When(x => x.EndDate.HasValue)
            .WithMessage("EndDate must be greater than or equal to StartDate");

        RuleFor(x => x.Location)
            .MaximumLength(200);

        RuleFor(x => x.Category)
            .MaximumLength(100);
    }
}
