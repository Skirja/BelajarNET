using BelajarNET.Services.Interfaces;

namespace BelajarNET.BackgroundServices;

public class BillingGeneratorService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<BillingGeneratorService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromHours(1);

    public BillingGeneratorService(
        IServiceProvider serviceProvider,
        ILogger<BillingGeneratorService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("BillingGeneratorService is starting");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = DateTimeOffset.UtcNow;

                // Check if it's the first day of the month at 00:05
                if (now.Day == 1 && now.Hour == 0 && now.Minute >= 5 && now.Minute < 10)
                {
                    _logger.LogInformation("Starting monthly invoice generation...");
                    await GenerateMonthlyInvoicesAsync(stoppingToken);
                }

                // Update overdue invoices daily at 01:00
                if (now.Hour == 1 && now.Minute >= 0 && now.Minute < 10)
                {
                    _logger.LogInformation("Starting overdue invoice update...");
                    await UpdateOverdueInvoicesAsync(stoppingToken);
                }

                // Wait for next check interval
                await Task.Delay(_checkInterval, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in BillingGeneratorService");
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        _logger.LogInformation("BillingGeneratorService is stopping");
    }

    private async Task GenerateMonthlyInvoicesAsync(CancellationToken ct)
    {
        using var scope = _serviceProvider.CreateScope();
        var invoiceService = scope.ServiceProvider.GetRequiredService<IInvoiceService>();

        try
        {
            await invoiceService.GenerateMonthlyInvoicesAsync(ct);
            _logger.LogInformation("Monthly invoices generated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate monthly invoices");
        }
    }

    private async Task UpdateOverdueInvoicesAsync(CancellationToken ct)
    {
        using var scope = _serviceProvider.CreateScope();
        var invoiceService = scope.ServiceProvider.GetRequiredService<IInvoiceService>();

        try
        {
            await invoiceService.UpdateOverdueInvoicesAsync(ct);
            _logger.LogInformation("Overdue invoices updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update overdue invoices");
        }
    }
}
