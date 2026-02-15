using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.User;

public record UpdateUserRequest
{
    public required string Email { get; init; }
    public required string FullName { get; init; }
    public required UserRole Role { get; init; }
    public string? PhoneNumber { get; init; }
}
