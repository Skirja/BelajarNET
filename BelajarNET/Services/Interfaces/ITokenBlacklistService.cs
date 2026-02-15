namespace BelajarNET.Services.Interfaces;

public interface ITokenBlacklistService
{
    Task BlacklistTokenAsync(string jti, DateTimeOffset expiresAt, CancellationToken ct = default);
    Task<bool> IsTokenBlacklistedAsync(string jti, CancellationToken ct = default);
    Task CleanupExpiredTokensAsync(CancellationToken ct = default);
}
