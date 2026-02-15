using BelajarNET.Models.DTOs.User;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username harus diisi")
            .MinimumLength(3).WithMessage("Username minimal 3 karakter")
            .MaximumLength(256).WithMessage("Username maksimal 256 karakter")
            .Matches(@"^[a-zA-Z0-9_.-]+$").WithMessage("Username hanya boleh berisi huruf, angka, underscore, titik, dan dash");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email harus diisi")
            .EmailAddress().WithMessage("Format email tidak valid")
            .MaximumLength(256).WithMessage("Email maksimal 256 karakter");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password harus diisi")
            .MinimumLength(8).WithMessage("Password minimal 8 karakter")
            .Matches(@"[A-Z]").WithMessage("Password harus mengandung minimal 1 huruf besar")
            .Matches(@"[a-z]").WithMessage("Password harus mengandung minimal 1 huruf kecil")
            .Matches(@"[0-9]").WithMessage("Password harus mengandung minimal 1 angka");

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
