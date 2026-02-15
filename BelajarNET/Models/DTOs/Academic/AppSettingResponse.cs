namespace BelajarNET.Models.DTOs.Academic;

public record AppSettingResponse
{
    public Guid Id { get; init; }
    public required string Key { get; init; }
    public required string Value { get; init; }
    public string? Description { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
}
