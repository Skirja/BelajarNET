using BelajarNET.Models.DTOs.Academic;
using BelajarNET.Models.DTOs.Common;

namespace BelajarNET.Services.Interfaces;

public interface IClassRoomService
{
    Task<PagedResult<ClassRoomResponse>> GetAllAsync(int page, int pageSize, Guid? academicYearId, int? gradeLevel, CancellationToken ct);
    Task<ClassRoomResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<ClassRoomResponse> CreateAsync(CreateClassRoomRequest request, CancellationToken ct);
    Task<ClassRoomResponse> UpdateAsync(Guid id, UpdateClassRoomRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
