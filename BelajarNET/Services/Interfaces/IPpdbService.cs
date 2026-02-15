using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Ppdb;
using BelajarNET.Models.Enums;

namespace BelajarNET.Services.Interfaces;

public interface IPpdbService
{
    Task<ApiResponse<PpdbRegistrationResponse>> RegisterAsync(RegisterPpdbRequest request, List<(string documentType, string filePath, string fileName)> documents, CancellationToken ct);
    Task<ApiResponse<PpdbRegistrationResponse>> GetByRegistrationNumberAsync(string registrationNumber, CancellationToken ct);
    Task<ApiResponse<PagedResult<PpdbRegistrationResponse>>> GetAllAsync(Guid? academicYearId, PpdbStatus? status, string? search, int page, int pageSize, CancellationToken ct);
    Task<ApiResponse<PpdbRegistrationResponse>> GetByIdAsync(Guid id, CancellationToken ct);
    Task<ApiResponse<PpdbRegistrationResponse>> UpdateStatusAsync(Guid id, UpdatePpdbStatusRequest request, CancellationToken ct);
    Task<ApiResponse<object>> PlaceStudentAsync(PlaceStudentRequest request, CancellationToken ct);
}
