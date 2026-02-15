namespace BelajarNET.Models.DTOs.Academic;

public record UpdateAppSettingRequest
{
    public required string Value { get; init; }
    public string? Description { get; init; }
}
