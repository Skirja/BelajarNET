using BelajarNET.Models.DTOs.Attendance;
using FluentValidation;

namespace BelajarNET.Validators;

public class TeacherCheckInRequestValidator : AbstractValidator<TeacherCheckInRequest>
{
    public TeacherCheckInRequestValidator()
    {
        RuleFor(x => x.Date)
            .NotEmpty()
            .WithMessage("Tanggal harus diisi")
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now))
            .WithMessage("Tidak bisa check-in untuk tanggal di masa depan");

        RuleFor(x => x.CheckInTime)
            .NotEmpty()
            .WithMessage("Waktu check-in harus diisi");

        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Status kehadiran tidak valid");

        RuleFor(x => x.Notes)
            .MaximumLength(500)
            .WithMessage("Catatan maksimal 500 karakter");

        RuleFor(x => x.Photo)
            .NotNull()
            .WithMessage("Foto bukti kehadiran harus diupload")
            .Must(file => file.Length > 0)
            .WithMessage("File foto tidak boleh kosong")
            .Must(file => file.Length <= 10 * 1024 * 1024) // 10 MB
            .WithMessage("Ukuran foto maksimal 10 MB")
            .Must(file =>
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                return allowedExtensions.Contains(extension);
            })
            .WithMessage("Format foto harus JPG, PNG, atau WEBP");
    }
}
