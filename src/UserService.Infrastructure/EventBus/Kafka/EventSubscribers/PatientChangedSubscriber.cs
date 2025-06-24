using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace UserService.Infrastructure.EventBus.Kafka.EventSubscribers;

public class PatientChangedSubscriber(
    ILogger<KafkaSubscriberBase> logger,
    IOptions<KafkaSettings> kafkaSetting,
    IntegrationEventFactory integrationEventFactory,
    IServiceScopeFactory serviceScopeFactory
)
    : KafkaSubscriberBase(logger, kafkaSetting, KafkaConstants.PatientTopic, KafkaConstants.UserServicePatientConsumerGroup)
{
    protected override async Task ProcessMessageAsync(EventEnvelope messageValue, CancellationToken stoppingToken)
    {
        try
        {
            var @event = integrationEventFactory.CreateEvent(messageValue.EventTypeName, messageValue.Message);
            if (@event is not null)
            {
                using var scope = serviceScopeFactory.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                await mediator.Publish(@event, stoppingToken);
                await Task.CompletedTask;
            }
            else
            {
                logger.LogWarning("Event type not found: {t}", messageValue.EventTypeName);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while processing the message.");
        }
    }
}