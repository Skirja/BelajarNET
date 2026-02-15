using BelajarNET.Data;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Helpers;

public class NisGenerator
{
    private readonly AppDbContext _context;

    public NisGenerator(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Generate NIS based on preset configuration from AppSetting
    /// Preset 1: {TahunMasuk}{Urutan:5} → 202500001
    /// Preset 2: {TahunMasuk}{Tingkat}{Urutan:4} → 20257001
    /// Preset 3: {Urutan:6} → 000001
    /// </summary>
    public async Task<string> GenerateNisAsync(int enrollmentYear, int gradeLevel, CancellationToken ct = default)
    {
        var presetSetting = await _context.AppSettings
            .FirstOrDefaultAsync(x => x.Key == "NisPreset", ct);

        var preset = presetSetting?.Value ?? "1";

        return preset switch
        {
            "1" => await GeneratePreset1Async(enrollmentYear, ct),
            "2" => await GeneratePreset2Async(enrollmentYear, gradeLevel, ct),
            "3" => await GeneratePreset3Async(ct),
            _ => await GeneratePreset1Async(enrollmentYear, ct)
        };
    }

    /// <summary>
    /// Preset 1: {TahunMasuk}{Urutan:5} → 202500001
    /// </summary>
    private async Task<string> GeneratePreset1Async(int enrollmentYear, CancellationToken ct)
    {
        var prefix = enrollmentYear.ToString();
        
        var lastNis = await _context.Students
            .Where(x => x.Nis.StartsWith(prefix))
            .OrderByDescending(x => x.Nis)
            .Select(x => x.Nis)
            .FirstOrDefaultAsync(ct);

        int sequence = 1;
        if (lastNis != null && lastNis.Length == 9)
        {
            var lastSequence = lastNis.Substring(4);
            if (int.TryParse(lastSequence, out int parsed))
            {
                sequence = parsed + 1;
            }
        }

        return $"{prefix}{sequence:D5}";
    }

    /// <summary>
    /// Preset 2: {TahunMasuk}{Tingkat}{Urutan:4} → 20257001
    /// </summary>
    private async Task<string> GeneratePreset2Async(int enrollmentYear, int gradeLevel, CancellationToken ct)
    {
        var prefix = $"{enrollmentYear}{gradeLevel}";
        
        var lastNis = await _context.Students
            .Where(x => x.Nis.StartsWith(prefix))
            .OrderByDescending(x => x.Nis)
            .Select(x => x.Nis)
            .FirstOrDefaultAsync(ct);

        int sequence = 1;
        if (lastNis != null && lastNis.Length == 9)
        {
            var lastSequence = lastNis.Substring(5);
            if (int.TryParse(lastSequence, out int parsed))
            {
                sequence = parsed + 1;
            }
        }

        return $"{prefix}{sequence:D4}";
    }

    /// <summary>
    /// Preset 3: {Urutan:6} → 000001
    /// </summary>
    private async Task<string> GeneratePreset3Async(CancellationToken ct)
    {
        var lastNis = await _context.Students
            .OrderByDescending(x => x.Nis)
            .Select(x => x.Nis)
            .FirstOrDefaultAsync(ct);

        int sequence = 1;
        if (lastNis != null && int.TryParse(lastNis, out int parsed))
        {
            sequence = parsed + 1;
        }

        return sequence.ToString("D6");
    }

    /// <summary>
    /// Validate if NIS already exists
    /// </summary>
    public async Task<bool> IsNisExistsAsync(string nis, CancellationToken ct = default)
    {
        return await _context.Students.AnyAsync(x => x.Nis == nis, ct);
    }
}
