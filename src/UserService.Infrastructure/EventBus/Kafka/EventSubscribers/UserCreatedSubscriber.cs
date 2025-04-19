namespace UserService.Infrastructure.EventBus.Kafka.EventSubscribers;

public class UserCreatedSubscriber(
    ILogger<KafkaSubscriberBase> logger,
    IOptions<KafkaSettings> kafkaSetting,
    IntegrationEventFactory integrationEventFactory,
    IServiceScopeFactory serviceScopeFactory
)
    : KafkaSubscriberBase(logger, kafkaSetting, KafkaConstants.UserChangedTopic, KafkaConstants.UserServiceUserConsumerGroup)
{
    protected override async Task ProcessMessageAsync(EventEnvelope messageValue, CancellationToken stoppingToken)
    {
        try
        {
            if (messageValue.Source == KafkaConstants.Source)
            {
                logger.LogInformation("Skipping event from self: {Source}", messageValue.Source);
                return;
            }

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