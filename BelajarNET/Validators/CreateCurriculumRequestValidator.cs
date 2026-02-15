using BelajarNET.Models.DTOs.Academic;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateCurriculumRequestValidator : AbstractValidator<CreateCurriculumRequest>
{
    public CreateCurriculumRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nama kurikulum wajib diisi")
            .MaximumLength(100).WithMessage("Nama kurikulum maksimal 100 karakter");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Deskripsi maksimal 500 karakter");
    }
}
