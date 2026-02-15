using BelajarNET.Services.Interfaces;

namespace BelajarNET.BackgroundServices;

public class TokenCleanupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TokenCleanupService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromHours(24);

    public TokenCleanupService(
        IServiceProvider serviceProvider,
        ILogger<TokenCleanupService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Token Cleanup Service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(_interval, stoppingToken);

                _logger.LogInformation("Starting token cleanup task");

                using var scope = _serviceProvider.CreateScope();
                var tokenBlacklistService = scope.ServiceProvider.GetRequiredService<ITokenBlacklistService>();

                await tokenBlacklistService.CleanupExpiredTokensAsync(stoppingToken);

                _logger.LogInformation("Token cleanup task completed");
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Token cleanup task cancelled");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during token cleanup");
            }
        }

        _logger.LogInformation("Token Cleanup Service stopped");
    }
}
