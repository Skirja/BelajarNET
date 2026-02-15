using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Ppdb;

namespace BelajarNET.Services.Interfaces;

public interface IPpdbQuotaService
{
    Task<ApiResponse<List<PpdbQuotaResponse>>> GetByAcademicYearAsync(Guid academicYearId, CancellationToken ct);
    Task<ApiResponse<PpdbQuotaResponse>> CreateAsync(CreatePpdbQuotaRequest request, CancellationToken ct);
    Task<ApiResponse<PpdbQuotaResponse>> UpdateAsync(Guid id, CreatePpdbQuotaRequest request, CancellationToken ct);
}
