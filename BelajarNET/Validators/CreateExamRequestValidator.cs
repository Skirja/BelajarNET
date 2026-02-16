using BelajarNET.Models.DTOs.Elearning;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateExamRequestValidator : AbstractValidator<CreateExamRequest>
{
    public CreateExamRequestValidator()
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
            .WithMessage("Judul ujian harus diisi")
            .MaximumLength(200)
            .WithMessage("Judul ujian maksimal 200 karakter");

        RuleFor(x => x.ExamType)
            .IsInEnum()
            .WithMessage("Tipe ujian tidak valid");

        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0)
            .WithMessage("Durasi harus lebih besar dari 0 menit")
            .LessThanOrEqualTo(300)
            .WithMessage("Durasi maksimal 300 menit (5 jam)");

        RuleFor(x => x.StartTime)
            .NotEmpty()
            .WithMessage("Waktu mulai harus diisi");

        RuleFor(x => x.EndTime)
            .NotEmpty()
            .WithMessage("Waktu selesai harus diisi")
            .GreaterThan(x => x.StartTime)
            .WithMessage("Waktu selesai harus lebih besar dari waktu mulai");

        RuleFor(x => x.QuestionIds)
            .NotEmpty()
            .WithMessage("Harus memilih minimal 1 soal")
            .Must(x => x.Distinct().Count() == x.Count)
            .WithMessage("Tidak boleh ada soal yang duplikat");
    }
}
