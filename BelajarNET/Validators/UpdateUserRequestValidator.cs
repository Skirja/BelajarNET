using BelajarNET.Models.DTOs.User;
using FluentValidation;

namespace BelajarNET.Validators;

public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email harus diisi")
            .EmailAddress().WithMessage("Format email tidak valid")
            .MaximumLength(256).WithMessage("Email maksimal 256 karakter");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Nama lengkap harus diisi")
            .MinimumLength(3).WithMessage("Nama lengkap minimal 3 karakter")
            .MaximumLength(200).WithMessage("Nama lengkap maksimal 200 karakter");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Role tidak valid");

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^[0-9+\-() ]*$").WithMessage("Format nomor telepon tidak valid")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber));
    }
}
