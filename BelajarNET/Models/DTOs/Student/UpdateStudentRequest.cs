using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Student;

public record UpdateStudentRequest
{
    public string? Nisn { get; init; }
    public required string FullName { get; init; }
    public string? PlaceOfBirth { get; init; }
    public DateOnly? DateOfBirth { get; init; }
    public string? Religion { get; init; }
    public string? Address { get; init; }
    public string? Phone { get; init; }
    public string? Email { get; init; }
    public string? FatherName { get; init; }
    public string? MotherName { get; init; }
    public string? ParentOccupation { get; init; }
    public string? ParentIncome { get; init; }
    public StudentStatus Status { get; init; }
}
