namespace UserService.Infrastructure.EventBus.Kafka.EventSubscribers;

public class UserCreatedSubscriber(
    ILogger<KafkaSubscriberBase<UserCreatedIntegrationEvent>> logger,
    IOptions<KafkaSettings> kafkaSetting,
    IntegrationEventFactory<UserCreatedIntegrationEvent> integrationEventFactory,
    IServiceScopeFactory serviceScopeFactory
)
    : KafkaSubscriberBase<UserCreatedIntegrationEvent>(logger, kafkaSetting, "user-topic", "user-user-group")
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