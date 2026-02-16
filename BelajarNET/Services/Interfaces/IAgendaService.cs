using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Cms;
using BelajarNET.Models.Enums;

namespace BelajarNET.Services.Interfaces;

public interface IAgendaService
{
    Task<PagedResult<AgendaResponse>> GetAllAsync(int page, int pageSize, ContentStatus? status, string? category, CancellationToken ct);
    Task<List<AgendaResponse>> GetUpcomingPublishedAsync(int limit, CancellationToken ct);
    Task<AgendaResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<AgendaResponse> CreateAsync(CreateAgendaRequest request, CancellationToken ct);
    Task<AgendaResponse> UpdateAsync(Guid id, UpdateAgendaRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
    Task<AgendaResponse> PublishAsync(Guid id, CancellationToken ct);
    Task<AgendaResponse> UnpublishAsync(Guid id, CancellationToken ct);
}
