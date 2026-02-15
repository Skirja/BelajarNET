using BelajarNET.Models.DTOs.Academic;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateSubjectRequestValidator : AbstractValidator<CreateSubjectRequest>
{
    public CreateSubjectRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Kode mata pelajaran wajib diisi")
            .MaximumLength(20).WithMessage("Kode maksimal 20 karakter");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nama mata pelajaran wajib diisi")
            .MaximumLength(100).WithMessage("Nama maksimal 100 karakter");

        RuleFor(x => x.CurriculumId)
            .NotEmpty().WithMessage("Kurikulum wajib dipilih");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Deskripsi maksimal 500 karakter");
    }
}
