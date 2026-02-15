using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.User;

namespace BelajarNET.Services.Interfaces;

public interface IUserService
{
    Task<PagedResult<UserResponse>> GetAllAsync(int page, int pageSize, string? search, CancellationToken ct = default);
    Task<UserResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken ct = default);
    Task<UserResponse> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<UserResponse> ToggleActiveAsync(Guid id, bool isActive, CancellationToken ct = default);
    Task<UserResponse> GetCurrentUserAsync(Guid userId, CancellationToken ct = default);
}
