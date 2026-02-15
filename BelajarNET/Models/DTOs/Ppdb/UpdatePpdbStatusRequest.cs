using BelajarNET.Models.Enums;

namespace BelajarNET.Models.DTOs.Ppdb;

public record UpdatePpdbStatusRequest
{
    public required PpdbStatus Status { get; init; }
    public string? RejectionReason { get; init; }
}
