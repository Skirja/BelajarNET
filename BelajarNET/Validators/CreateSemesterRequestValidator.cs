using BelajarNET.Models.DTOs.Academic;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateSemesterRequestValidator : AbstractValidator<CreateSemesterRequest>
{
    public CreateSemesterRequestValidator()
    {
        RuleFor(x => x.AcademicYearId)
            .NotEmpty().WithMessage("Tahun akademik wajib dipilih");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Tipe semester tidak valid");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Tanggal mulai wajib diisi");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("Tanggal selesai wajib diisi")
            .GreaterThan(x => x.StartDate).WithMessage("Tanggal selesai harus lebih besar dari tanggal mulai");
    }
}
