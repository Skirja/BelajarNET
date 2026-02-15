using BelajarNET.Models.DTOs.Auth;
using FluentValidation;

namespace BelajarNET.Validators;

public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshTokenRequestValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token harus diisi");
    }
}
