namespace BelajarNET.Models.Entities;

/// <summary>
/// Komponen penilaian per mata pelajaran per semester
/// Contoh: Tugas Harian (25%), PH (25%), PTS (25%), PAS (25%)
/// Total weight per subject per semester harus = 100%
/// </summary>
public class GradeComponent : BaseEntity
{
    public Guid SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    public Guid SemesterId { get; set; }
    public Semester Semester { get; set; } = null!;

    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Bobot persentase (0-100)
    /// Contoh: 25.00 = 25%
    /// </summary>
    public decimal Weight { get; set; }

    // Navigation
    public ICollection<Grade> Grades { get; set; } = [];
}
