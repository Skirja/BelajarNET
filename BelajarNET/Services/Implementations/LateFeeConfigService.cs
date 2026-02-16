using AutoMapper;
using BelajarNET.Data;
using BelajarNET.Models.DTOs.Finance;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class LateFeeConfigService : ILateFeeConfigService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public LateFeeConfigService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<LateFeeConfigResponse?> GetByAcademicYearAsync(Guid academicYearId, CancellationToken ct)
    {
        var config = await _context.LateFeeConfigs
            .Include(lfc => lfc.AcademicYear)
            .FirstOrDefaultAsync(lfc => lfc.AcademicYearId == academicYearId, ct);

        if (config == null)
            return null;

        return new LateFeeConfigResponse
        {
            Id = config.Id,
            AcademicYearId = config.AcademicYearId,
            AcademicYearName = config.AcademicYear.Name,
            IsEnabled = config.IsEnabled,
            FeeType = config.FeeType,
            Amount = config.Amount,
            MaxFee = config.MaxFee,
            CreatedAt = config.CreatedAt
        };
    }

    public async Task<LateFeeConfigResponse> CreateOrUpdateAsync(LateFeeConfigRequest request, CancellationToken ct)
    {
        var existingConfig = await _context.LateFeeConfigs
            .FirstOrDefaultAsync(lfc => lfc.AcademicYearId == request.AcademicYearId, ct);

        if (existingConfig != null)
        {
            existingConfig.IsEnabled = request.IsEnabled;
            existingConfig.FeeType = request.FeeType;
            existingConfig.Amount = request.Amount;
            existingConfig.MaxFee = request.MaxFee;

            await _context.SaveChangesAsync(ct);

            return (await GetByAcademicYearAsync(request.AcademicYearId, ct))!;
        }

        var config = new LateFeeConfig
        {
            AcademicYearId = request.AcademicYearId,
            IsEnabled = request.IsEnabled,
            FeeType = request.FeeType,
            Amount = request.Amount,
            MaxFee = request.MaxFee
        };

        _context.LateFeeConfigs.Add(config);
        await _context.SaveChangesAsync(ct);

        return (await GetByAcademicYearAsync(request.AcademicYearId, ct))!;
    }
}
