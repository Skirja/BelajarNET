using BelajarNET.Models.DTOs.Academic;
using FluentValidation;

namespace BelajarNET.Validators;

public class UpdateAcademicYearRequestValidator : AbstractValidator<UpdateAcademicYearRequest>
{
    public UpdateAcademicYearRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nama tahun akademik wajib diisi")
            .MaximumLength(50).WithMessage("Nama tahun akademik maksimal 50 karakter");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Tanggal mulai wajib diisi");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("Tanggal selesai wajib diisi")
            .GreaterThan(x => x.StartDate).WithMessage("Tanggal selesai harus lebih besar dari tanggal mulai");
    }
}
