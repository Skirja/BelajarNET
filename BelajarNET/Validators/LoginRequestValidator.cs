using BelajarNET.Models.DTOs.Auth;
using FluentValidation;

namespace BelajarNET.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username harus diisi")
            .MaximumLength(256).WithMessage("Username maksimal 256 karakter");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password harus diisi");
    }
}
