using BelajarNET.Models.DTOs.Academic;

namespace BelajarNET.Services.Interfaces;

public interface IAppSettingService
{
    Task<List<AppSettingResponse>> GetAllAsync(CancellationToken ct);
    Task<AppSettingResponse?> GetByKeyAsync(string key, CancellationToken ct);
    Task<AppSettingResponse> UpdateAsync(string key, UpdateAppSettingRequest request, CancellationToken ct);
}
