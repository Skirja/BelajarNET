namespace BelajarNET.Models.DTOs.Attendance;

/// <summary>
/// Rekap kehadiran siswa per semester
/// </summary>
public record StudentAttendanceRecapResponse
{
    public Guid StudentId { get; init; }
    public string StudentName { get; init; } = string.Empty;
    public string StudentNis { get; init; } = string.Empty;
    public string ClassName { get; init; } = string.Empty;
    public Guid SemesterId { get; init; }
    public string SemesterName { get; init; } = string.Empty;
    public int TotalPresent { get; init; }
    public int TotalExcused { get; init; }
    public int TotalSick { get; init; }
    public int TotalAbsent { get; init; }
    public int TotalMeetings { get; init; }
    public decimal AttendancePercentage { get; init; }
    public List<SubjectAttendanceDetail> SubjectDetails { get; init; } = new();
}

public record SubjectAttendanceDetail
{
    public Guid SubjectId { get; init; }
    public string SubjectName { get; init; } = string.Empty;
    public int Present { get; init; }
    public int Excused { get; init; }
    public int Sick { get; init; }
    public int Absent { get; init; }
    public int TotalMeetings { get; init; }
}
