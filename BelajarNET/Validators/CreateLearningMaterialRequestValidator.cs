using BelajarNET.Models.DTOs.Elearning;
using BelajarNET.Models.Enums;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateLearningMaterialRequestValidator : AbstractValidator<CreateLearningMaterialRequest>
{
    public CreateLearningMaterialRequestValidator()
    {
        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage("SubjectId harus diisi");

        RuleFor(x => x.ClassRoomId)
            .NotEmpty()
            .WithMessage("ClassRoomId harus diisi");

        RuleFor(x => x.SemesterId)
            .NotEmpty()
            .WithMessage("SemesterId harus diisi");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Judul harus diisi")
            .MaximumLength(200)
            .WithMessage("Judul maksimal 200 karakter");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithMessage("Deskripsi maksimal 2000 karakter");

        RuleFor(x => x.MaterialType)
            .IsInEnum()
            .WithMessage("Tipe materi tidak valid");

        RuleFor(x => x.ExternalUrl)
            .MaximumLength(1000)
            .WithMessage("URL maksimal 1000 karakter")
            .Must(uri => string.IsNullOrEmpty(uri) || Uri.IsWellFormedUriString(uri, UriKind.Absolute))
            .WithMessage("Format URL tidak valid");

        When(x => x.MaterialType == MaterialType.Link, () =>
        {
            RuleFor(x => x.ExternalUrl)
                .NotEmpty()
                .WithMessage("URL harus diisi untuk tipe Link");
        });
    }
}
