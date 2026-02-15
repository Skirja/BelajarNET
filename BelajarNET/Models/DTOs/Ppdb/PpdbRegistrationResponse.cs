using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Ppdb;

public record PpdbRegistrationResponse
{
    public Guid Id { get; init; }
    public Guid AcademicYearId { get; init; }
    public string AcademicYearName { get; init; } = string.Empty;
    public string RegistrationNumber { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public Gender Gender { get; init; }
    public string PlaceOfBirth { get; init; } = string.Empty;
    public DateOnly DateOfBirth { get; init; }
    public string? Religion { get; init; }
    public string Address { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string ParentName { get; init; } = string.Empty;
    public string ParentPhone { get; init; } = string.Empty;
    public string? PreviousSchool { get; init; }
    public PpdbStatus Status { get; init; }
    public string? RejectionReason { get; init; }
    public List<PpdbDocumentResponse> Documents { get; init; } = new();
    public DateTimeOffset CreatedAt { get; init; }
}
