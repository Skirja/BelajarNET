using BelajarNET.Models.DTOs.Cms;

namespace BelajarNET.Services.Interfaces;

public interface IStaticPageService
{
    Task<List<StaticPageResponse>> GetAllAsync(CancellationToken ct);
    Task<StaticPageResponse?> GetBySlugAsync(string slug, CancellationToken ct);
    Task<StaticPageResponse> UpdateAsync(string slug, UpdateStaticPageRequest request, CancellationToken ct);
}
