using BelajarNET.Data;
using BelajarNET.Models.Entities;
using BelajarNET.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BelajarNET.BackgroundServices;

public class SeedDataService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SeedDataService> _logger;

    public SeedDataService(
        IServiceProvider serviceProvider,
        ILogger<SeedDataService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        try
        {
            await SeedAdminUserAsync(userManager);
            await SeedAppSettingsAsync(context);

            _logger.LogInformation("Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while seeding database");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    private async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager)
    {
        var adminUsername = "admin";
        var existingAdmin = await userManager.FindByNameAsync(adminUsername);

        if (existingAdmin == null)
        {
            var adminUser = new ApplicationUser
            {
                UserName = adminUsername,
                Email = "admin@school.local",
                FullName = "System Administrator",
                Role = UserRole.Admin,
                IsActive = true,
                EmailConfirmed = true,
                CreatedAt = DateTimeOffset.UtcNow
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123456");

            if (result.Succeeded)
            {
                _logger.LogInformation("Admin user created successfully");
                _logger.LogWarning("Default admin password is 'Admin@123456'. Please change it immediately!");
            }
            else
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Failed to create admin user: {Errors}", errors);
            }
        }
        else
        {
            _logger.LogInformation("Admin user already exists, skipping seed");
        }
    }

    private async Task SeedAppSettingsAsync(AppDbContext context)
    {
        var nisPresetKey = "NisPreset";
        var existingSetting = await context.AppSettings
            .Where(s => s.Key == nisPresetKey)
            .FirstOrDefaultAsync();

        if (existingSetting == null)
        {
            var nisPresetSetting = new AppSetting
            {
                Key = nisPresetKey,
                Value = "1",
                Description = "Format NIS: 1={TahunMasuk}{Urutan:5}, 2={TahunMasuk}{Tingkat}{Urutan:4}, 3={Urutan:6}"
            };

            context.AppSettings.Add(nisPresetSetting);
            await context.SaveChangesAsync();

            _logger.LogInformation("NIS preset setting created");
        }
        else
        {
            _logger.LogInformation("App settings already exist, skipping seed");
        }
    }
}
