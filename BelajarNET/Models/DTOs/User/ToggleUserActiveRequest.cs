namespace BelajarNET.Models.DTOs.User;

public record ToggleUserActiveRequest
{
    public required bool IsActive { get; init; }
}
