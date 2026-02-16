using BelajarNET.Models.Enums;

namespace BelajarNET.Services.Interfaces;

public interface IExportService
{
    Task<byte[]> ExportAttendanceToExcelAsync(
        Guid? classRoomId,
        Guid? semesterId,
        DateOnly? startDate,
        DateOnly? endDate,
        CancellationToken ct = default);

    Task<byte[]> ExportGradesToExcelAsync(
        Guid classRoomId,
        Guid semesterId,
        CancellationToken ct = default);

    Task<byte[]> ExportFinanceReportToExcelAsync(
        int year,
        int month,
        CancellationToken ct = default);

    Task<byte[]> ExportStudentsToExcelAsync(
        Guid? classRoomId,
        StudentStatus? status,
        CancellationToken ct = default);
}
