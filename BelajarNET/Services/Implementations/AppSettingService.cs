using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.DTOs.Academic;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class AppSettingService : IAppSettingService
{
    private readonly AppDbContext _context;
    private readonly ILogger<AppSettingService> _logger;

    public AppSettingService(AppDbContext context, ILogger<AppSettingService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<AppSettingResponse>> GetAllAsync(CancellationToken ct)
    {
        var settings = await _context.AppSettings
            .OrderBy(x => x.Key)
            .ToListAsync(ct);

        return settings.Select(x => new AppSettingResponse
        {
            Id = x.Id,
            Key = x.Key,
            Value = x.Value,
            Description = x.Description,
            CreatedAt = x.CreatedAt,
            UpdatedAt = x.UpdatedAt
        }).ToList();
    }

    public async Task<AppSettingResponse?> GetByKeyAsync(string key, CancellationToken ct)
    {
        var setting = await _context.AppSettings
            .FirstOrDefaultAsync(x => x.Key == key, ct);

        if (setting is null) return null;

        return new AppSettingResponse
        {
            Id = setting.Id,
            Key = setting.Key,
            Value = setting.Value,
            Description = setting.Description,
            CreatedAt = setting.CreatedAt,
            UpdatedAt = setting.UpdatedAt
        };
    }

    public async Task<AppSettingResponse> UpdateAsync(string key, UpdateAppSettingRequest request, CancellationToken ct)
    {
        var setting = await _context.AppSettings
            .FirstOrDefaultAsync(x => x.Key == key, ct);

        if (setting is null)
        {
            throw new NotFoundException($"Setting dengan key '{key}' tidak ditemukan");
        }

        setting.Value = request.Value;
        setting.Description = request.Description;

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Setting {Key} berhasil diupdate", key);

        return new AppSettingResponse
        {
            Id = setting.Id,
            Key = setting.Key,
            Value = setting.Value,
            Description = setting.Description,
            CreatedAt = setting.CreatedAt,
            UpdatedAt = setting.UpdatedAt
        };
    }
}
