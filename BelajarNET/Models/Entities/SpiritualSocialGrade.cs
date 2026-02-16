using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

/// <summary>
/// Penilaian sikap spiritual (KI-1) dan sosial (KI-2)
/// Predikat: SB (Sangat Baik), B (Baik), C (Cukup), K (Kurang)
/// </summary>
public class SpiritualSocialGrade : BaseEntity
{
    public Guid StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public Guid SemesterId { get; set; }
    public Semester Semester { get; set; } = null!;

    public AttitudeType Type { get; set; }

    /// <summary>
    /// Predikat: "SB", "B", "C", "K"
    /// </summary>
    public string Grade { get; set; } = string.Empty;

    /// <summary>
    /// Catatan deskripsi narasi
    /// </summary>
    public string? Description { get; set; }
}
