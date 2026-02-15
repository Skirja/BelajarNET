using System.IdentityModel.Tokens.Jwt;
using BelajarNET.Services.Interfaces;

namespace BelajarNET.Middleware;

public class TokenBlacklistMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenBlacklistMiddleware> _logger;

    public TokenBlacklistMiddleware(RequestDelegate next, ILogger<TokenBlacklistMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ITokenBlacklistService tokenBlacklistService)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var jti = context.User.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;

            if (!string.IsNullOrEmpty(jti))
            {
                var isBlacklisted = await tokenBlacklistService.IsTokenBlacklistedAsync(jti);

                if (isBlacklisted)
                {
                    _logger.LogWarning("Blacklisted token attempted to access: {JTI}", jti);
                    
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";
                    
                    await context.Response.WriteAsJsonAsync(new
                    {
                        type = "https://tools.ietf.org/html/rfc7235#section-3.1",
                        title = "Unauthorized",
                        status = 401,
                        detail = "Token telah direvoke. Silakan login kembali.",
                        instance = context.Request.Path.Value
                    });
                    
                    return;
                }
            }
        }

        await _next(context);
    }
}
