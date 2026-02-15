using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.User;

public record CreateUserRequest
{
    public required string Username { get; init; }
    public required string Email { get; init; }
    public required string Password { get; init; }
    public required string FullName { get; init; }
    public required UserRole Role { get; init; }
    public string? PhoneNumber { get; init; }
}
