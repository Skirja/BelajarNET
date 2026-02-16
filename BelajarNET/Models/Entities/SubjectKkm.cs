namespace BelajarNET.Models.Entities;

/// <summary>
/// Kriteria Ketuntasan Minimal (KKM) per mata pelajaran per tahun akademik
/// </summary>
public class SubjectKkm : BaseEntity
{
    public Guid SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    public Guid AcademicYearId { get; set; }
    public AcademicYear AcademicYear { get; set; } = null!;

    /// <summary>
    /// Nilai KKM (0-100)
    /// Contoh: 75
    /// </summary>
    public decimal KkmValue { get; set; }
}
