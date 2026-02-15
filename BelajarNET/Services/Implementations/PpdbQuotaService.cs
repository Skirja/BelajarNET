using BelajarNET.Data;
using BelajarNET.Exceptions;
using BelajarNET.Models.DTOs.Common;
using BelajarNET.Models.DTOs.Ppdb;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class PpdbQuotaService : IPpdbQuotaService
{
    private readonly AppDbContext _context;
    private readonly ILogger<PpdbQuotaService> _logger;

    public PpdbQuotaService(AppDbContext context, ILogger<PpdbQuotaService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ApiResponse<List<PpdbQuotaResponse>>> GetByAcademicYearAsync(Guid academicYearId, CancellationToken ct)
    {
        var quotas = await _context.PpdbQuotas
            .Include(x => x.AcademicYear)
            .Where(x => x.AcademicYearId == academicYearId)
            .OrderBy(x => x.GradeLevel)
            .ToListAsync(ct);

        var response = new List<PpdbQuotaResponse>();

        foreach (var quota in quotas)
        {
            var registeredCount = await _context.PpdbRegistrations
                .Join(
                    _context.ClassRooms,
                    ppdb => ppdb.Id,
                    cls => cls.Id,
                    (ppdb, cls) => new { ppdb, cls })
                .CountAsync(x =>
                    x.ppdb.AcademicYearId == academicYearId &&
                    x.cls.GradeLevel == quota.GradeLevel &&
                    x.ppdb.Status == Models.Enums.PpdbStatus.Placed,
                    ct);

            response.Add(new PpdbQuotaResponse
            {
                Id = quota.Id,
                AcademicYearId = quota.AcademicYearId,
                AcademicYearName = quota.AcademicYear?.Name ?? string.Empty,
                GradeLevel = quota.GradeLevel,
                QuotaPerGrade = quota.QuotaPerGrade,
                CurrentRegistered = registeredCount,
                Remaining = quota.QuotaPerGrade - registeredCount
            });
        }

        return new ApiResponse<List<PpdbQuotaResponse>>(true, "Data kuota berhasil diambil", response);
    }

    public async Task<ApiResponse<PpdbQuotaResponse>> CreateAsync(CreatePpdbQuotaRequest request, CancellationToken ct)
    {
        var academicYear = await _context.AcademicYears
            .FirstOrDefaultAsync(x => x.Id == request.AcademicYearId, ct);

        if (academicYear == null)
            throw new NotFoundException("Tahun akademik tidak ditemukan");

        if (request.GradeLevel < 7 || request.GradeLevel > 9)
            throw new BadRequestException("Tingkat kelas harus 7, 8, atau 9");

        var existing = await _context.PpdbQuotas
            .FirstOrDefaultAsync(x =>
                x.AcademicYearId == request.AcademicYearId &&
                x.GradeLevel == request.GradeLevel,
                ct);

        if (existing != null)
            throw new ConflictException($"Kuota untuk tingkat {request.GradeLevel} sudah ada");

        var quota = new PpdbQuota
        {
            AcademicYearId = request.AcademicYearId,
            GradeLevel = request.GradeLevel,
            QuotaPerGrade = request.QuotaPerGrade
        };

        _context.PpdbQuotas.Add(quota);
        await _context.SaveChangesAsync(ct);

        var response = new PpdbQuotaResponse
        {
            Id = quota.Id,
            AcademicYearId = quota.AcademicYearId,
            AcademicYearName = academicYear.Name,
            GradeLevel = quota.GradeLevel,
            QuotaPerGrade = quota.QuotaPerGrade,
            CurrentRegistered = 0,
            Remaining = quota.QuotaPerGrade
        };

        return new ApiResponse<PpdbQuotaResponse>(true, "Kuota berhasil dibuat", response);
    }

    public async Task<ApiResponse<PpdbQuotaResponse>> UpdateAsync(Guid id, CreatePpdbQuotaRequest request, CancellationToken ct)
    {
        var quota = await _context.PpdbQuotas
            .Include(x => x.AcademicYear)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (quota == null)
            throw new NotFoundException("Kuota tidak ditemukan");

        quota.QuotaPerGrade = request.QuotaPerGrade;

        await _context.SaveChangesAsync(ct);

        var response = new PpdbQuotaResponse
        {
            Id = quota.Id,
            AcademicYearId = quota.AcademicYearId,
            AcademicYearName = quota.AcademicYear?.Name ?? string.Empty,
            GradeLevel = quota.GradeLevel,
            QuotaPerGrade = quota.QuotaPerGrade,
            CurrentRegistered = 0,
            Remaining = quota.QuotaPerGrade
        };

        return new ApiResponse<PpdbQuotaResponse>(true, "Kuota berhasil diupdate", response);
    }
}
