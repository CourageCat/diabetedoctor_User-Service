using UserService.Contract.Services.User.Events;

namespace UserService.Application.UseCases.V1.Events;

public sealed class WhenUserChangeEventHandler
    : IDomainEventHandler<UserCreatedEvent>
{
    private readonly IEventPublisher _publisher;

    public WhenUserChangeEventHandler(IEventPublisher publisher)
    {
        _publisher = publisher;
    }

    public async Task Handle(UserCreatedEvent request, CancellationToken cancellationToken)
    {
        var userCreatedIntegrationEvent = new UserCreatedIntegrationEvent
        {
            UserId = request.UserId.ToString(),
            FullName = request.FullName,
            AvatarUrl = request.Avatar,
        };

        await _publisher.PublishAsync(KafkaConstants.UserTopic, userCreatedIntegrationEvent);
    }
}
