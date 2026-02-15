namespace BelajarNET.Models.Entities;

public class PpdbDocument : BaseEntity
{
    public required Guid PpdbRegistrationId { get; set; }
    public required string DocumentType { get; set; }
    public required string FilePath { get; set; }
    public required string FileName { get; set; }

    // Navigation property
    public PpdbRegistration? PpdbRegistration { get; set; }
}
