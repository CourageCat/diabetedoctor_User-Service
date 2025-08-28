// using Microsoft.Extensions.DependencyInjection;
// using Microsoft.Extensions.Hosting;
// using Microsoft.Extensions.Logging;
//
// namespace UserService.Infrastructure.Outbox;
//
// internal class CarePlanNotificationBackgroundService(
//     ILogger<CarePlanNotificationBackgroundService> logger,
//     IServiceScopeFactory serviceScopeFactory) : BackgroundService
// {
//     private const int CarePlanNotificationWorkerFrequency = 3;
//
//     protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//     {
//         // try
//         {
//             logger.LogInformation("Starting outbox background service");
//
//             while (!stoppingToken.IsCancellationRequested)
//             {
//                 using var scope = serviceScopeFactory.CreateScope();
//                 var outboxProcessor = scope.ServiceProvider.GetRequiredService<OutboxProcessor>();
//                 await outboxProcessor.ExecuteSchedule(stoppingToken);
//                 await Task.Delay(TimeSpan.FromSeconds(CarePlanNotificationWorkerFrequency), stoppingToken);
//             }
//         }
//         catch (OperationCanceledException)
//         {
//             logger.LogInformation("CarePlanNotificationWorker cancelled");
//         }
//         catch (Exception ex)
//         {
//             logger.LogError(ex, "An error occurred in CarePlanNotificationWorker");
//         }
//         finally
//         {
//             logger.LogInformation("CarePlanNotificationWorker finished ...");
//         }
//     }
// }