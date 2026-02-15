using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Schedule;

namespace BelajarNET.Services.Interfaces;

public interface IScheduleService
{
    Task<PagedResult<ScheduleResponse>> GetAllAsync(
        int page, 
        int pageSize, 
        Guid? academicYearId, 
        Guid? semesterId, 
        Guid? classRoomId, 
        Guid? teacherId, 
        DayOfWeek? dayOfWeek,
        CancellationToken ct);
    Task<ScheduleResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<ScheduleResponse> CreateAsync(CreateScheduleRequest request, CancellationToken ct);
    Task<ScheduleResponse> UpdateAsync(Guid id, UpdateScheduleRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
