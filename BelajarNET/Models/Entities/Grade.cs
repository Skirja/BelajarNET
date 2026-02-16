namespace BelajarNET.Models.Entities;

/// <summary>
/// Nilai siswa per komponen penilaian
/// Contoh: Nilai Tugas Harian Matematika untuk siswa X di semester Ganjil
/// </summary>
public class Grade : BaseEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public Guid SubjectId { get; set; }
    public Subject Subject { get; set; } = null!;

    public Guid GradeComponentId { get; set; }
    public GradeComponent GradeComponent { get; set; } = null!;

    public Guid SemesterId { get; set; }
    public Semester Semester { get; set; } = null!;

    /// <summary>
    /// Nilai angka (0-100)
    /// </summary>
    public decimal Score { get; set; }
}
