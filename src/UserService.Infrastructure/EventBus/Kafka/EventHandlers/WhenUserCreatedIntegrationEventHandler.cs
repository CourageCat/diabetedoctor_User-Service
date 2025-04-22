using UserService.Contract.Services.User.Commands;

namespace UserService.Infrastructure.EventBus.Kafka.EventHandlers;

public class WhenUserCreatedIntegrationEventHandler
    (ISender sender)
    : IIntegrationEventHandler<UserCreatedIntegrationEvent>
{
    public async Task Handle(UserCreatedIntegrationEvent request, CancellationToken cancellationToken)
    {
        await sender.Send(new CreateUserCommand(request.FullName, Contract.DTOs.GenderDto.Male, UserId: Guid.Parse(request.UserId)), cancellationToken);
    }
}