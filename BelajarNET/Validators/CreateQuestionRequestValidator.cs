using BelajarNET.Models.DTOs.Elearning;
using BelajarNET.Models.Enums;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateQuestionRequestValidator : AbstractValidator<CreateQuestionRequest>
{
    public CreateQuestionRequestValidator()
    {
        RuleFor(x => x.SubjectId)
            .NotEmpty()
            .WithMessage("SubjectId harus diisi");

        RuleFor(x => x.QuestionType)
            .IsInEnum()
            .WithMessage("Tipe soal tidak valid");

        RuleFor(x => x.QuestionText)
            .NotEmpty()
            .WithMessage("Teks soal harus diisi")
            .MaximumLength(5000)
            .WithMessage("Teks soal maksimal 5000 karakter");

        RuleFor(x => x.Points)
            .GreaterThan(0)
            .WithMessage("Poin harus lebih besar dari 0")
            .LessThanOrEqualTo(100)
            .WithMessage("Poin maksimal 100");

        When(x => x.QuestionType == QuestionType.MultipleChoice, () =>
        {
            RuleFor(x => x.OptionA)
                .NotEmpty()
                .WithMessage("Opsi A harus diisi untuk soal pilihan ganda");

            RuleFor(x => x.OptionB)
                .NotEmpty()
                .WithMessage("Opsi B harus diisi untuk soal pilihan ganda");

            RuleFor(x => x.CorrectAnswer)
                .NotEmpty()
                .WithMessage("Jawaban benar harus diisi untuk soal pilihan ganda")
                .Must(x => new[] { "A", "B", "C", "D", "E" }.Contains(x))
                .WithMessage("Jawaban benar harus A, B, C, D, atau E");
        });
    }
}
