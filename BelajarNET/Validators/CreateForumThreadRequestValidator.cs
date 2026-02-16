using BelajarNET.Models.DTOs.Elearning;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateForumThreadRequestValidator : AbstractValidator<CreateForumThreadRequest>
{
    public CreateForumThreadRequestValidator()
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
            .WithMessage("Judul thread harus diisi")
            .MaximumLength(200)
            .WithMessage("Judul thread maksimal 200 karakter");

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Konten thread harus diisi")
            .MaximumLength(10000)
            .WithMessage("Konten thread maksimal 10000 karakter");
    }
}
