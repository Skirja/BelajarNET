using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Cms;

namespace BelajarNET.Services.Interfaces;

public interface INewsCategoryService
{
    Task<PagedResult<NewsCategoryResponse>> GetAllAsync(int page, int pageSize, string? search, CancellationToken ct);
    Task<NewsCategoryResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<NewsCategoryResponse> CreateAsync(CreateNewsCategoryRequest request, CancellationToken ct);
    Task<NewsCategoryResponse> UpdateAsync(Guid id, UpdateNewsCategoryRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
