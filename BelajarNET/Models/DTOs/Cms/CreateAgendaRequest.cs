using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Cms;

public record CreateAgendaRequest
{
    public required string Title { get; init; }
    public string? Description { get; init; }
    public DateTimeOffset StartDate { get; init; }
    public DateTimeOffset? EndDate { get; init; }
    public string? Location { get; init; }
    public string? Category { get; init; }
}
