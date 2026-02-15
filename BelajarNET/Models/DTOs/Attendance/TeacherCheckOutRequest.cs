namespace BelajarNET.Models.DTOs.Attendance;

/// <summary>
/// Request untuk teacher check-out
/// </summary>
public record TeacherCheckOutRequest
{
    public required TimeOnly CheckOutTime { get; init; }
    public string? Notes { get; init; }
}
