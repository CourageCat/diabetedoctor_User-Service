using Microsoft.Extensions.Logging;
using UserService.Contract.EventBus.Abstractions.Messages;
using UserService.Contract.EventBus.IntegrationEvents.UserInfo;
using UserService.Contract.Services.Patients.Commands;
using UserService.Contract.Services.Users;

namespace UserService.Application.UseCases.V1.IntegrationEvents;

public class UserIntegrationEventHandler
    (ISender sender, ILogger<UserInfoAuthCreatedIntegrationEvent> logger)
    : IIntegrationEventHandler<UserInfoAuthCreatedIntegrationEvent>
{
    public async Task Handle(UserInfoAuthCreatedIntegrationEvent @event, CancellationToken cancellationToken)
    {
        if (@event.UserId == null){
            logger.LogWarning("Skipping because User Id is missing!");
            return;
        }

        if (@event.Role == (int)RoleType.Patient)
        {
            await sender.Send(new PatientCreatedAuthCommand()
            {
                UserId = @event.UserId,
                PhoneNumber = @event.PhoneNumber!,
            }, cancellationToken);
        }
    }
}
