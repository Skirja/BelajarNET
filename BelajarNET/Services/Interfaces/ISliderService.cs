using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Cms;

namespace BelajarNET.Services.Interfaces;

public interface ISliderService
{
    Task<PagedResult<SliderResponse>> GetAllAsync(int page, int pageSize, bool? isActive, CancellationToken ct);
    Task<List<SliderResponse>> GetActiveOrderedAsync(CancellationToken ct);
    Task<SliderResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<SliderResponse> CreateAsync(CreateSliderRequest request, IFormFile image, CancellationToken ct);
    Task<SliderResponse> UpdateAsync(Guid id, UpdateSliderRequest request, IFormFile? image, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
