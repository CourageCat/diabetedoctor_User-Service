using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UserService.Application.Helper;
using UserService.Contract.Enums;
using UserService.Contract.EventBus.IntegrationEvents.CarePlan;
using UserService.Contract.Helpers;
using UserService.Domain.Enums;
using UserService.Domain.Models;
using UserService.Persistence;

namespace UserService.Infrastructure.Outbox;

internal class CarePlanNotificationBackgroundService(
    ILogger<CarePlanNotificationBackgroundService> logger,
    IServiceScopeFactory serviceScopeFactory, IOptions<KafkaSettings> kafkaSettings) : BackgroundService
{
    private const int CarePlanNotificationWorkerFrequency = 3;
    private const int BatchSize = 100;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(CarePlanNotificationWorkerFrequency), stoppingToken);
                using var scope = serviceScopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var carePlanNotification = await db.CarePlanMeasurementInstances.Where(instance =>
                        instance.ScheduledAt - DateTime.UtcNow <= TimeSpan.FromMinutes(5) &&
                        instance.ScheduledAt - DateTime.UtcNow >= TimeSpan.FromMinutes(0) &&
                        instance.IsNotified == false)
                    .Include(instance => instance.PatientProfile).OrderBy(instance => instance.ScheduledAt)
                    .Take(BatchSize)
                    .ToListAsync(stoppingToken);
                if (carePlanNotification.Count == 0) continue;
        
                foreach (var carePlan in carePlanNotification)
                {
                    try
                    {
                        var @event = MapToIntegrationEvent(carePlan);
                        if (@event is null)
                            throw new InvalidOperationException($"EventType could not be deserialized.");

                        var outboxEvent =
                            OutboxEventExtension.ToOutboxEvent(kafkaSettings.Value.CarePlanTopic,
                                @event);
                        db.OutboxEvents.Add(outboxEvent);
                        carePlan.MarkNotified(); 
                    }
                    catch (Exception ex)
                    {
                        logger.LogInformation(ex.ToString());
                    }
                    db.CarePlanMeasurementInstances.Update(carePlan);
                    await db.SaveChangesAsync(stoppingToken);
                }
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

    private CarePlanNotificationScheduledIntegrationEvent MapToIntegrationEvent(CarePlanMeasurementInstance instance)
    {
        return new CarePlanNotificationScheduledIntegrationEvent()
        {
            UserId = instance.PatientProfile.UserId,
            CarePlanId = instance.Id,
            RecordType = instance.RecordType.ToEnum<RecordType, RecordEnum>(),
            ScheduledAt = DateTimeHelper.ToLocalTime(NationEnum.VietNam, instance.ScheduledAt).ToString("HH:mm"),
        };
    }
}