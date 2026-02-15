using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Teacher;

namespace BelajarNET.Services.Interfaces;

public interface ITeacherService
{
    Task<PagedResult<TeacherResponse>> GetAllAsync(int page, int pageSize, string? search, CancellationToken ct);
    Task<TeacherResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<TeacherResponse> CreateAsync(CreateTeacherRequest request, CancellationToken ct);
    Task<TeacherResponse> UpdateAsync(Guid id, UpdateTeacherRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
    Task AssignSubjectsAsync(AssignSubjectsRequest request, CancellationToken ct);
    Task<List<Guid>> GetAssignedSubjectIdsAsync(Guid teacherId, CancellationToken ct);
}
