namespace BelajarNET.Models.DTOs.Ppdb;

public record PpdbQuotaResponse
{
    public Guid Id { get; init; }
    public Guid AcademicYearId { get; init; }
    public string AcademicYearName { get; init; } = string.Empty;
    public int GradeLevel { get; init; }
    public int QuotaPerGrade { get; init; }
    public int CurrentRegistered { get; init; }
    public int Remaining { get; init; }
}
