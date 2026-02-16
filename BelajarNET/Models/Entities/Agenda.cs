using BelajarNET.Models.Enums;

namespace BelajarNET.Models.Entities;

public class Agenda : BaseEntity
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; }
    public string? Location { get; set; }
    public string? Category { get; set; }
    public ContentStatus Status { get; set; }
}
