using UserService.Contract.Services.User.Commands;

namespace UserService.Infrastructure.EventBus.Kafka.EventHandlers;

public class WhenUserCreatedIntegrationEventHandler
    (ISender sender, ILogger<WhenUserCreatedIntegrationEventHandler> logger)
    : IIntegrationEventHandler<UserCreatedIntegrationEvent>
{
    public async Task Handle(UserCreatedIntegrationEvent request, CancellationToken cancellationToken)
    {
        logger.LogInformation("User created event received: {userId}", request.UserId);
        await sender.Send(new CreateUserCommand(request.FullName, Contract.DTOs.GenderDto.Male, UserId: Guid.Parse(request.UserId)), cancellationToken);
    }
}