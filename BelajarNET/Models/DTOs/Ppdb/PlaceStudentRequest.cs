namespace BelajarNET.Models.DTOs.Ppdb;

public record PlaceStudentRequest
{
    public required Guid PpdbRegistrationId { get; init; }
    public required Guid ClassRoomId { get; init; }
    public required string Username { get; init; }
    public required string Email { get; init; }
    public required string Password { get; init; }
    public string? Nisn { get; init; }
}
