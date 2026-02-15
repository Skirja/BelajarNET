using FluentValidation;
using BelajarNET.Models.DTOs.Ppdb;

namespace BelajarNET.Validators;

public class PlaceStudentRequestValidator : AbstractValidator<PlaceStudentRequest>
{
    public PlaceStudentRequestValidator()
    {
        RuleFor(x => x.PpdbRegistrationId)
            .NotEmpty()
            .WithMessage("ID pendaftaran harus diisi");

        RuleFor(x => x.ClassRoomId)
            .NotEmpty()
            .WithMessage("ID kelas harus diisi");

        RuleFor(x => x.Username)
            .NotEmpty()
            .WithMessage("Username harus diisi")
            .MinimumLength(3)
            .WithMessage("Username minimal 3 karakter")
            .MaximumLength(256)
            .WithMessage("Username maksimal 256 karakter")
            .Matches(@"^[a-zA-Z0-9._-]+$")
            .WithMessage("Username hanya boleh mengandung huruf, angka, titik, underscore, dan dash");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email harus diisi")
            .EmailAddress()
            .WithMessage("Format email tidak valid")
            .MaximumLength(256)
            .WithMessage("Email maksimal 256 karakter");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password harus diisi")
            .MinimumLength(8)
            .WithMessage("Password minimal 8 karakter")
            .Matches(@"[A-Z]")
            .WithMessage("Password harus mengandung minimal 1 huruf besar")
            .Matches(@"[a-z]")
            .WithMessage("Password harus mengandung minimal 1 huruf kecil")
            .Matches(@"[0-9]")
            .WithMessage("Password harus mengandung minimal 1 angka");
    }
}
