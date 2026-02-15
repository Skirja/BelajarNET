using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Student;

namespace BelajarNET.Services.Interfaces;

public interface IStudentService
{
    Task<ApiResponse<PagedResult<StudentResponse>>> GetAllAsync(Guid? classRoomId, string? search, int page, int pageSize, CancellationToken ct);
    Task<ApiResponse<StudentResponse>> GetByIdAsync(Guid id, CancellationToken ct);
    Task<ApiResponse<StudentResponse>> UpdateAsync(Guid id, UpdateStudentRequest request, CancellationToken ct);
    Task<ApiResponse<object>> AssignClassAsync(AssignClassRequest request, CancellationToken ct);
    Task<ApiResponse<List<StudentResponse>>> GetByClassRoomAsync(Guid classRoomId, CancellationToken ct);
}
