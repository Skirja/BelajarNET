using BelajarNET.Models.DTOs.Cms;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateNewsCategoryRequestValidator : AbstractValidator<CreateNewsCategoryRequest>
{
    public CreateNewsCategoryRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Slug)
            .NotEmpty()
            .MaximumLength(150)
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$")
            .WithMessage("Slug must be lowercase alphanumeric with hyphens only");
    }
}
