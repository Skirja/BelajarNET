using FluentValidation;
using BelajarNET.Models.DTOs.Extracurricular;

namespace BelajarNET.Validators;

public class CreateExtracurricularRequestValidator : AbstractValidator<CreateExtracurricularRequest>
{
    public CreateExtracurricularRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Nama ekstrakurikuler harus diisi")
            .MinimumLength(3)
            .WithMessage("Nama ekstrakurikuler minimal 3 karakter")
            .MaximumLength(100)
            .WithMessage("Nama ekstrakurikuler maksimal 100 karakter");

        RuleFor(x => x.AcademicYearId)
            .NotEmpty()
            .WithMessage("Tahun akademik harus diisi");
    }
}
