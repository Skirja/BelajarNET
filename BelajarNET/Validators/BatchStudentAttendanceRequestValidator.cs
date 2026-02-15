using BelajarNET.Models.DTOs.Attendance;
using FluentValidation;

namespace BelajarNET.Validators;

public class BatchStudentAttendanceRequestValidator : AbstractValidator<BatchStudentAttendanceRequest>
{
    public BatchStudentAttendanceRequestValidator()
    {
        RuleFor(x => x.ScheduleId)
            .NotEmpty()
            .WithMessage("Schedule ID harus diisi");

        RuleFor(x => x.Date)
            .NotEmpty()
            .WithMessage("Tanggal harus diisi")
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now))
            .WithMessage("Tidak bisa input absensi untuk tanggal di masa depan");

        RuleFor(x => x.Attendances)
            .NotNull()
            .WithMessage("Daftar kehadiran harus diisi")
            .NotEmpty()
            .WithMessage("Minimal harus ada 1 siswa");

        RuleForEach(x => x.Attendances).ChildRules(attendance =>
        {
            attendance.RuleFor(x => x.StudentId)
                .NotEmpty()
                .WithMessage("Student ID harus diisi");

            attendance.RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage("Status kehadiran tidak valid");

            attendance.RuleFor(x => x.Notes)
                .MaximumLength(500)
                .WithMessage("Catatan maksimal 500 karakter");
        });
    }
}
