using BelajarNET.Models.DTOs.Academic;
using FluentValidation;

namespace BelajarNET.Validators;

public class CreateClassRoomRequestValidator : AbstractValidator<CreateClassRoomRequest>
{
    public CreateClassRoomRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nama kelas wajib diisi")
            .MaximumLength(50).WithMessage("Nama kelas maksimal 50 karakter");

        RuleFor(x => x.GradeLevel)
            .InclusiveBetween(7, 9).WithMessage("Tingkat kelas harus 7, 8, atau 9");

        RuleFor(x => x.Capacity)
            .GreaterThan(0).WithMessage("Kapasitas harus lebih dari 0")
            .LessThanOrEqualTo(50).WithMessage("Kapasitas maksimal 50 siswa");

        RuleFor(x => x.RoomLocation)
            .MaximumLength(100).WithMessage("Lokasi ruangan maksimal 100 karakter");

        RuleFor(x => x.AcademicYearId)
            .NotEmpty().WithMessage("Tahun akademik wajib dipilih");
    }
}
