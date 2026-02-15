namespace BelajarNET.Models.DTOs.Ppdb;

public record CreatePpdbQuotaRequest
{
    public required Guid AcademicYearId { get; init; }
    public required int GradeLevel { get; init; }
    public required int QuotaPerGrade { get; init; }
}
