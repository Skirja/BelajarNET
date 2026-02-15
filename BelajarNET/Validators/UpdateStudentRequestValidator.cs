using FluentValidation;
using BelajarNET.Models.DTOs.Student;

namespace BelajarNET.Validators;

public class UpdateStudentRequestValidator : AbstractValidator<UpdateStudentRequest>
{
    public UpdateStudentRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .WithMessage("Nama lengkap harus diisi")
            .MinimumLength(3)
            .WithMessage("Nama lengkap minimal 3 karakter")
            .MaximumLength(200)
            .WithMessage("Nama lengkap maksimal 200 karakter");

        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("Format email tidak valid")
            .MaximumLength(256)
            .WithMessage("Email maksimal 256 karakter");

        RuleFor(x => x.Phone)
            .Matches(@"^[\d\s\+\-\(\)]+$")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone))
            .WithMessage("Nomor HP tidak valid");
    }
}
