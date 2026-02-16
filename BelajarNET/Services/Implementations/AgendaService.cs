using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.Common;
using BelajarNET.Models.DTOs.Cms;
using BelajarNET.Models.Entities;
using BelajarNET.Models.Enums;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class AgendaService : IAgendaService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public AgendaService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResult<AgendaResponse>> GetAllAsync(int page, int pageSize, ContentStatus? status, string? category, CancellationToken ct)
    {
        var query = _context.Agendas.AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(x => x.Category == category);
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderBy(x => x.StartDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var responses = _mapper.Map<List<AgendaResponse>>(items);

        return new PagedResult<AgendaResponse>(
            responses,
            totalCount,
            page,
            pageSize,
            (int)Math.Ceiling(totalCount / (double)pageSize)
        );
    }

    public async Task<List<AgendaResponse>> GetUpcomingPublishedAsync(int limit, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;

        var agendas = await _context.Agendas
            .Where(x => x.Status == ContentStatus.Published && x.StartDate >= now)
            .OrderBy(x => x.StartDate)
            .Take(limit)
            .ToListAsync(ct);

        return _mapper.Map<List<AgendaResponse>>(agendas);
    }

    public async Task<AgendaResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var agenda = await _context.Agendas.FindAsync([id], ct);
        return agenda is null ? null : _mapper.Map<AgendaResponse>(agenda);
    }

    public async Task<AgendaResponse> CreateAsync(CreateAgendaRequest request, CancellationToken ct)
    {
        var agenda = new Agenda
        {
            Title = request.Title,
            Description = request.Description,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Location = request.Location,
            Category = request.Category,
            Status = ContentStatus.Draft
        };

        _context.Agendas.Add(agenda);
        await _context.SaveChangesAsync(ct);

        return _mapper.Map<AgendaResponse>(agenda);
    }

    public async Task<AgendaResponse> UpdateAsync(Guid id, UpdateAgendaRequest request, CancellationToken ct)
    {
        var agenda = await _context.Agendas.FindAsync([id], ct);
        if (agenda is null)
            throw new NotFoundException($"Agenda with ID {id} not found");

        agenda.Title = request.Title;
        agenda.Description = request.Description;
        agenda.StartDate = request.StartDate;
        agenda.EndDate = request.EndDate;
        agenda.Location = request.Location;
        agenda.Category = request.Category;

        await _context.SaveChangesAsync(ct);

        return _mapper.Map<AgendaResponse>(agenda);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var agenda = await _context.Agendas.FindAsync([id], ct);
        if (agenda is null)
            throw new NotFoundException($"Agenda with ID {id} not found");

        _context.Agendas.Remove(agenda);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<AgendaResponse> PublishAsync(Guid id, CancellationToken ct)
    {
        var agenda = await _context.Agendas.FindAsync([id], ct);
        if (agenda is null)
            throw new NotFoundException($"Agenda with ID {id} not found");

        agenda.Status = ContentStatus.Published;

        await _context.SaveChangesAsync(ct);

        return _mapper.Map<AgendaResponse>(agenda);
    }

    public async Task<AgendaResponse> UnpublishAsync(Guid id, CancellationToken ct)
    {
        var agenda = await _context.Agendas.FindAsync([id], ct);
        if (agenda is null)
            throw new NotFoundException($"Agenda with ID {id} not found");

        agenda.Status = ContentStatus.Draft;

        await _context.SaveChangesAsync(ct);

        return _mapper.Map<AgendaResponse>(agenda);
    }
}
