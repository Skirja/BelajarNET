using BelajarNET.Models.DTOs.Schedule;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateScheduleRequestValidator : AbstractValidator<CreateScheduleRequest>
{
    public CreateScheduleRequestValidator()
    {
        RuleFor(x => x.AcademicYearId)
            .NotEmpty().WithMessage("Tahun akademik wajib dipilih");

        RuleFor(x => x.SemesterId)
            .NotEmpty().WithMessage("Semester wajib dipilih");

        RuleFor(x => x.ClassRoomId)
            .NotEmpty().WithMessage("Kelas wajib dipilih");

        RuleFor(x => x.SubjectId)
            .NotEmpty().WithMessage("Mata pelajaran wajib dipilih");

        RuleFor(x => x.TeacherId)
            .NotEmpty().WithMessage("Guru wajib dipilih");

        RuleFor(x => x.DayOfWeek)
            .IsInEnum().WithMessage("Hari tidak valid");

        RuleFor(x => x.EndTime)
            .GreaterThan(x => x.StartTime).WithMessage("Waktu selesai harus lebih besar dari waktu mulai");
    }
}
