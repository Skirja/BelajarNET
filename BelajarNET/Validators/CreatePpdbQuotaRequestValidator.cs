using FluentValidation;
using BelajarNET.Models.DTOs.Ppdb;

namespace BelajarNET.Validators;

public class CreatePpdbQuotaRequestValidator : AbstractValidator<CreatePpdbQuotaRequest>
{
    public CreatePpdbQuotaRequestValidator()
    {
        RuleFor(x => x.AcademicYearId)
            .NotEmpty()
            .WithMessage("Tahun akademik harus diisi");

        RuleFor(x => x.GradeLevel)
            .InclusiveBetween(7, 9)
            .WithMessage("Tingkat kelas harus 7, 8, atau 9");

        RuleFor(x => x.QuotaPerGrade)
            .GreaterThan(0)
            .WithMessage("Kuota harus lebih dari 0")
            .LessThanOrEqualTo(500)
            .WithMessage("Kuota maksimal 500 siswa");
    }
}
