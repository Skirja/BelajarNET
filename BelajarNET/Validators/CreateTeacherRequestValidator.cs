using BelajarNET.Models.DTOs.Teacher;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateTeacherRequestValidator : AbstractValidator<CreateTeacherRequest>
{
    public CreateTeacherRequestValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username wajib diisi")
            .MinimumLength(3).WithMessage("Username minimal 3 karakter")
            .MaximumLength(256).WithMessage("Username maksimal 256 karakter")
            .Matches(@"^[a-zA-Z0-9._-]+$").WithMessage("Username hanya boleh berisi huruf, angka, titik, underscore, dan dash");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email wajib diisi")
            .EmailAddress().WithMessage("Format email tidak valid")
            .MaximumLength(256).WithMessage("Email maksimal 256 karakter");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password wajib diisi")
            .MinimumLength(8).WithMessage("Password minimal 8 karakter")
            .Matches(@"[A-Z]").WithMessage("Password harus mengandung minimal 1 huruf besar")
            .Matches(@"[a-z]").WithMessage("Password harus mengandung minimal 1 huruf kecil")
            .Matches(@"[0-9]").WithMessage("Password harus mengandung minimal 1 angka");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Nama lengkap wajib diisi")
            .MinimumLength(3).WithMessage("Nama lengkap minimal 3 karakter")
            .MaximumLength(200).WithMessage("Nama lengkap maksimal 200 karakter");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Jenis kelamin tidak valid");

        RuleFor(x => x.Phone)
            .Matches(@"^[0-9+\-() ]*$").WithMessage("Format nomor telepon tidak valid")
            .When(x => !string.IsNullOrEmpty(x.Phone));
    }
}
