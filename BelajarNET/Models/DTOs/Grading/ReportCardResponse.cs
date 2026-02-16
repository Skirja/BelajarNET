namespace BelajarNET.Models.DTOs.Grading;

/// <summary>
/// Response untuk raport siswa per semester
/// </summary>
public record ReportCardResponse
{
    public required StudentInfo Student { get; init; }
    public required SemesterInfo Semester { get; init; }
    public AttitudeGrade? SpiritualGrade { get; init; }
    public AttitudeGrade? SocialGrade { get; init; }
    public required List<SubjectGrade> Subjects { get; init; }
    public required List<ExtracurricularGrade> Extracurriculars { get; init; }
    public required AttendanceSummary Attendance { get; init; }
}

public record StudentInfo
{
    public required string Nis { get; init; }
    public required string Name { get; init; }
    public required string ClassName { get; init; }
}

public record SemesterInfo
{
    public required string Name { get; init; }
    public required string AcademicYear { get; init; }
}

public record AttitudeGrade
{
    public required string Grade { get; init; }
    public string? Description { get; init; }
}

public record SubjectGrade
{
    public required string SubjectName { get; init; }
    public required decimal Kkm { get; init; }
    public required List<ComponentGrade> Components { get; init; }
    public required decimal FinalScore { get; init; }
    public required string Predicate { get; init; }
    public required string Description { get; init; }
}

public record ComponentGrade
{
    public required string Name { get; init; }
    public required decimal Weight { get; init; }
    public required decimal Score { get; init; }
}

public record ExtracurricularGrade
{
    public required string Name { get; init; }
    public required string Grade { get; init; }
    public string? Description { get; init; }
}

public record AttendanceSummary
{
    public required int Present { get; init; }
    public required int Sick { get; init; }
    public required int Excused { get; init; }
    public required int Absent { get; init; }
}
