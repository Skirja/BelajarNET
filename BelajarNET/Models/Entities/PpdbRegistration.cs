using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

public class PpdbRegistration : BaseEntity
{
    public required Guid AcademicYearId { get; set; }
    public required string RegistrationNumber { get; set; }
    public required string FullName { get; set; }
    public required Gender Gender { get; set; }
    public required string PlaceOfBirth { get; set; }
    public required DateOnly DateOfBirth { get; set; }
    public string? Religion { get; set; }
    public required string Address { get; set; }
    public string? Phone { get; set; }
    public required string ParentName { get; set; }
    public required string ParentPhone { get; set; }
    public string? PreviousSchool { get; set; }
    public PpdbStatus Status { get; set; }
    public string? RejectionReason { get; set; }

    // Navigation properties
    public AcademicYear? AcademicYear { get; set; }
    public ICollection<PpdbDocument> Documents { get; set; } = new List<PpdbDocument>();
}
