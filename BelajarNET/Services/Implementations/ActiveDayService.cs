using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.DTOs.Academic;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class ActiveDayService : IActiveDayService
{
    private readonly AppDbContext _context;
    private readonly ILogger<ActiveDayService> _logger;

    public ActiveDayService(AppDbContext context, ILogger<ActiveDayService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<ActiveDayResponse>> GetByAcademicYearAsync(Guid academicYearId, CancellationToken ct)
    {
        var academicYear = await _context.AcademicYears.FindAsync([academicYearId], ct);
        if (academicYear is null)
        {
            throw new NotFoundException($"Tahun akademik dengan ID '{academicYearId}' tidak ditemukan");
        }

        var activeDays = await _context.ActiveDays
            .Where(x => x.AcademicYearId == academicYearId)
            .OrderBy(x => x.DayOfWeek)
            .ToListAsync(ct);

        return activeDays.Select(x => new ActiveDayResponse
        {
            Id = x.Id,
            AcademicYearId = x.AcademicYearId,
            DayOfWeek = x.DayOfWeek,
            DayName = x.DayOfWeek.ToString(),
            IsActive = x.IsActive
        }).ToList();
    }

    public async Task<List<ActiveDayResponse>> UpdateActiveDaysAsync(UpdateActiveDaysRequest request, CancellationToken ct)
    {
        var academicYear = await _context.AcademicYears.FindAsync([request.AcademicYearId], ct);
        if (academicYear is null)
        {
            throw new NotFoundException($"Tahun akademik dengan ID '{request.AcademicYearId}' tidak ditemukan");
        }

        var existingActiveDays = await _context.ActiveDays
            .Where(x => x.AcademicYearId == request.AcademicYearId)
            .ToListAsync(ct);

        _context.ActiveDays.RemoveRange(existingActiveDays);

        var allDays = Enum.GetValues<DayOfWeek>();
        var newActiveDays = new List<ActiveDay>();

        foreach (var day in allDays)
        {
            var activeDay = new ActiveDay
            {
                AcademicYearId = request.AcademicYearId,
                DayOfWeek = day,
                IsActive = request.ActiveDays.Contains(day)
            };
            newActiveDays.Add(activeDay);
        }

        _context.ActiveDays.AddRange(newActiveDays);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Konfigurasi hari aktif untuk tahun akademik {Year} berhasil diupdate", academicYear.Name);

        return newActiveDays.Select(x => new ActiveDayResponse
        {
            Id = x.Id,
            AcademicYearId = x.AcademicYearId,
            DayOfWeek = x.DayOfWeek,
            DayName = x.DayOfWeek.ToString(),
            IsActive = x.IsActive
        }).OrderBy(x => x.DayOfWeek).ToList();
    }
}
