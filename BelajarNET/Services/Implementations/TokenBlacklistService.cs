using BelajarNET.Data;
using BelajarNET.Models.Entities;
using BelajarNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.Services.Implementations;

public class TokenBlacklistService : ITokenBlacklistService
{
    private readonly AppDbContext _context;
    private readonly ILogger<TokenBlacklistService> _logger;

    public TokenBlacklistService(AppDbContext context, ILogger<TokenBlacklistService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task BlacklistTokenAsync(string jti, DateTimeOffset expiresAt, CancellationToken ct = default)
    {
        var blacklistedToken = new TokenBlacklist
        {
            Token = jti,
            ExpiresAt = expiresAt,
            RevokedAt = DateTimeOffset.UtcNow
        };

        _context.TokenBlacklists.Add(blacklistedToken);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Token {JTI} added to blacklist", jti);
    }

    public async Task<bool> IsTokenBlacklistedAsync(string jti, CancellationToken ct = default)
    {
        return await _context.TokenBlacklists
            .AnyAsync(t => t.Token == jti, ct);
    }

    public async Task CleanupExpiredTokensAsync(CancellationToken ct = default)
    {
        var now = DateTimeOffset.UtcNow;
        var expiredTokens = await _context.TokenBlacklists
            .Where(t => t.ExpiresAt < now)
            .ToListAsync(ct);

        if (expiredTokens.Count > 0)
        {
            _context.TokenBlacklists.RemoveRange(expiredTokens);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Cleaned up {Count} expired tokens from blacklist", expiredTokens.Count);
        }
    }
}
