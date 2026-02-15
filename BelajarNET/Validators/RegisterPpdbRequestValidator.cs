using FluentValidation;
using BelajarNET.Models.DTOs.Ppdb;

namespace BelajarNET.Validators;

public class RegisterPpdbRequestValidator : AbstractValidator<RegisterPpdbRequest>
{
    public RegisterPpdbRequestValidator()
    {
        RuleFor(x => x.AcademicYearId)
            .NotEmpty()
            .WithMessage("Tahun akademik harus diisi");

        RuleFor(x => x.FullName)
            .NotEmpty()
            .WithMessage("Nama lengkap harus diisi")
            .MinimumLength(3)
            .WithMessage("Nama lengkap minimal 3 karakter")
            .MaximumLength(200)
            .WithMessage("Nama lengkap maksimal 200 karakter");

        RuleFor(x => x.PlaceOfBirth)
            .NotEmpty()
            .WithMessage("Tempat lahir harus diisi")
            .MaximumLength(100)
            .WithMessage("Tempat lahir maksimal 100 karakter");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .WithMessage("Tanggal lahir harus diisi")
            .Must(BeValidAge)
            .WithMessage("Usia minimal 10 tahun dan maksimal 18 tahun");

        RuleFor(x => x.Address)
            .NotEmpty()
            .WithMessage("Alamat harus diisi")
            .MaximumLength(500)
            .WithMessage("Alamat maksimal 500 karakter");

        RuleFor(x => x.ParentName)
            .NotEmpty()
            .WithMessage("Nama orang tua harus diisi")
            .MaximumLength(200)
            .WithMessage("Nama orang tua maksimal 200 karakter");

        RuleFor(x => x.ParentPhone)
            .NotEmpty()
            .WithMessage("Nomor HP orang tua harus diisi")
            .Matches(@"^[\d\s\+\-\(\)]+$")
            .WithMessage("Nomor HP tidak valid");
    }

    private bool BeValidAge(DateOnly dateOfBirth)
    {
        var age = DateTime.Now.Year - dateOfBirth.Year;
        if (DateTime.Now.DayOfYear < dateOfBirth.DayOfYear)
            age--;

        return age >= 10 && age <= 18;
    }
}
