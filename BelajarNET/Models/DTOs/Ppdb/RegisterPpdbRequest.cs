using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Ppdb;

public record RegisterPpdbRequest
{
    public required Guid AcademicYearId { get; init; }
    public required string FullName { get; init; }
    public required Gender Gender { get; init; }
    public required string PlaceOfBirth { get; init; }
    public required DateOnly DateOfBirth { get; init; }
    public string? Religion { get; init; }
    public required string Address { get; init; }
    public string? Phone { get; init; }
    public required string ParentName { get; init; }
    public required string ParentPhone { get; init; }
    public string? PreviousSchool { get; init; }
}
