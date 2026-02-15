using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Extracurricular;

namespace BelajarNET.Services.Interfaces;

public interface IExtracurricularService
{
    Task<ApiResponse<PagedResult<ExtracurricularResponse>>> GetAllAsync(Guid? academicYearId, string? search, int page, int pageSize, CancellationToken ct);
    Task<ApiResponse<ExtracurricularResponse>> GetByIdAsync(Guid id, CancellationToken ct);
    Task<ApiResponse<ExtracurricularResponse>> CreateAsync(CreateExtracurricularRequest request, CancellationToken ct);
    Task<ApiResponse<ExtracurricularResponse>> UpdateAsync(Guid id, UpdateExtracurricularRequest request, CancellationToken ct);
    Task<ApiResponse<object>> DeleteAsync(Guid id, CancellationToken ct);
    Task<ApiResponse<object>> EnrollStudentAsync(EnrollStudentRequest request, CancellationToken ct);
    Task<ApiResponse<object>> UpdateGradeAsync(Guid studentExtracurricularId, UpdateExtracurricularGradeRequest request, CancellationToken ct);
}
