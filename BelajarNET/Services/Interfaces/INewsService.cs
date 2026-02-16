using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Cms;
using BelajarNET.Models.Enums;

namespace BelajarNET.Services.Interfaces;

public interface INewsService
{
    Task<PagedResult<NewsResponse>> GetAllAsync(int page, int pageSize, Guid? categoryId, ContentStatus? status, string? search, CancellationToken ct);
    Task<NewsResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<NewsResponse?> GetBySlugAsync(string slug, CancellationToken ct);
    Task<NewsResponse> CreateAsync(CreateNewsRequest request, IFormFile? featuredImage, Guid authorUserId, CancellationToken ct);
    Task<NewsResponse> UpdateAsync(Guid id, UpdateNewsRequest request, IFormFile? featuredImage, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
    Task<NewsResponse> PublishAsync(Guid id, CancellationToken ct);
    Task<NewsResponse> UnpublishAsync(Guid id, CancellationToken ct);
}
