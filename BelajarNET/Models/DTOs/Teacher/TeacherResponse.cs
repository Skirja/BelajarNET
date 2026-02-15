using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Teacher;

public record TeacherResponse
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string? Nip { get; init; }
    public string? Nuptk { get; init; }
    public required string FullName { get; init; }
    public Gender Gender { get; init; }
    public required string GenderName { get; init; }
    public string? PlaceOfBirth { get; init; }
    public DateOnly? DateOfBirth { get; init; }
    public string? Address { get; init; }
    public string? Phone { get; init; }
    public string? Email { get; init; }
    public string? LastEducation { get; init; }
    public string? EmploymentStatus { get; init; }
    public string? PhotoPath { get; init; }
    public required string Username { get; init; }
    public bool IsActive { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}
