using BelajarNET.Models.DTOs.Cms;
using FluentValidation;

namespace BelajarNET.Validators;

public class UpdateSliderRequestValidator : AbstractValidator<UpdateSliderRequest>
{
    public UpdateSliderRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Subtitle)
            .MaximumLength(300);

        RuleFor(x => x.LinkUrl)
            .MaximumLength(500)
            .Must(BeValidUrl)
            .When(x => !string.IsNullOrWhiteSpace(x.LinkUrl))
            .WithMessage("LinkUrl must be a valid URL");

        RuleFor(x => x.OrderIndex)
            .GreaterThanOrEqualTo(0);
    }

    private bool BeValidUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return true;
        return Uri.TryCreate(url, UriKind.Absolute, out _);
    }
}
