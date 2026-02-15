using BelajarNET.Models.DTOs.Auth;
using FluentValidation;

namespace BelajarNET.Validators;

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Password saat ini harus diisi");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Password baru harus diisi")
            .MinimumLength(8).WithMessage("Password minimal 8 karakter")
            .Matches(@"[A-Z]").WithMessage("Password harus mengandung minimal 1 huruf besar")
            .Matches(@"[a-z]").WithMessage("Password harus mengandung minimal 1 huruf kecil")
            .Matches(@"[0-9]").WithMessage("Password harus mengandung minimal 1 angka");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithMessage("Konfirmasi password harus diisi")
            .Equal(x => x.NewPassword).WithMessage("Konfirmasi password tidak cocok dengan password baru");
    }
}
