namespace BelajarNET.Models.Entities;

public class TokenBlacklist : BaseEntity
{
    public required string Token { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset RevokedAt { get; set; }
}
