using BelajarNET.Models.DTOs.Elearning;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateForumReplyRequestValidator : AbstractValidator<CreateForumReplyRequest>
{
    public CreateForumReplyRequestValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Konten balasan harus diisi")
            .MaximumLength(10000)
            .WithMessage("Konten balasan maksimal 10000 karakter");
    }
}
