using System.Data.Entity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using UserService.Contract.Enums;
using UserService.Contract.EventBus.IntegrationEvents.CarePlan;
using UserService.Contract.Helpers;
using UserService.Domain.Enums;
using UserService.Domain.Models;
using UserService.Persistence;

namespace UserService.Infrastructure.Outbox;

internal class CarePlanNotificationBackgroundService(
    ILogger<CarePlanNotificationBackgroundService> logger,
    IServiceScopeFactory serviceScopeFactory) : BackgroundService
{
    private const int CarePlanNotificationWorkerFrequency = 3;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            logger.LogInformation("Starting CarePlanNotificationBackgroundService");

            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = serviceScopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var carePlanNotification = await db.CarePlanMeasurementInstances.Where(instance =>
                    instance.ScheduledAt - DateTime.UtcNow <= TimeSpan.FromMinutes(5) && instance.IsNotified == false).Include(instance => instance.PatientProfile).ToListAsync(stoppingToken);
                await Task.Delay(TimeSpan.FromSeconds(CarePlanNotificationWorkerFrequency), stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("CarePlanNotificationBackgroundService cancelled");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred in CarePlanNotificationBackgroundService");
        }
        finally
        {
            logger.LogInformation("CarePlanNotificationBackgroundService finished ...");
        }
    }

    public CarePlanNotificationScheduledIntegrationEvent MapToIntegrationEvent(CarePlanMeasurementInstance instance)
    {
        return new CarePlanNotificationScheduledIntegrationEvent()
        {
            UserId = instance.PatientProfile.UserId,
            CarePlanId = instance.Id,
            RecordType = instance.RecordType.ToEnum<RecordType, RecordEnum>(),
            ScheduledAt = instance.ScheduledAt,
        };
    }
}