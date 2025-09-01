using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using UserService.Persistence;

namespace UserService.Infrastructure.Outbox;

internal class UserPackageExpirationBackgroundService(
    ILogger<UserPackageExpirationBackgroundService> logger,
    IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    private const int UserPackageExpirationWorkerFrequency = 3;
    private const int BatchSize = 50;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(UserPackageExpirationWorkerFrequency), stoppingToken);
                using var scope = serviceScopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var userPackagesExpired = await db.UserPackages.Where(up => DateTime.UtcNow >= up.ExpireDate).Take(BatchSize).ToListAsync(stoppingToken);
                if (userPackagesExpired.Count == 0) continue;
                foreach (var userPackage in userPackagesExpired)
                {
                    try
                    {
                        userPackage.SetExpired();
                    }
                    catch (Exception ex)
                    {
                        logger.LogInformation(ex.ToString());
                    }
                    db.UserPackages.Update(userPackage);
                    await db.SaveChangesAsync(stoppingToken);
                }

            }
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("UserPackageExpirationBackgroundService cancelled");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred in UserPackageExpirationBackgroundService");
        }
        finally
        {
            logger.LogInformation("UserPackageExpirationBackgroundService finished ...");
        }
    }
}