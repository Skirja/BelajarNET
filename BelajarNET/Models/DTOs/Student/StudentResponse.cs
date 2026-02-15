using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Student;

public record StudentResponse
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string Nis { get; init; } = string.Empty;
    public string? Nisn { get; init; }
    public string FullName { get; init; } = string.Empty;
    public Gender Gender { get; init; }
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
    public string? PreviousSchool { get; init; }
    public string? PhotoPath { get; init; }
    public int EnrollmentYear { get; init; }
    public StudentStatus Status { get; init; }
    public string? CurrentClassName { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
