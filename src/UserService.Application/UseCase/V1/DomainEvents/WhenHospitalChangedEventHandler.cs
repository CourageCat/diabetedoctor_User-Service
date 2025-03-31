using UserService.Contract.EventBus.Abstractions;
using UserService.Contract.EventBus.Events;
using UserService.Contract.Services.Hospital;

namespace UserService.Application.UseCase.V1.DomainEvents;

public sealed class WhenHospitalChangedEventHandler
    (IEventPublisher publisher)
    : IDomainEventHandler<HospitalCreatedEvent>
{
    public async Task Handle(HospitalCreatedEvent hospitalCreatedEvent, CancellationToken cancellationToken)
    {
        // Gửi event đi sang auth service để tạo tài khoản
        var hospitalRegisteredIntegrationEvent = new HospitalRegisteredIntegrationEvent
        {
            Id = Guid.NewGuid(),
            HospitalName = hospitalCreatedEvent.HospitalName,
            Avatar = hospitalCreatedEvent.Avatar,
            Password = hospitalCreatedEvent.Password,
            Email = hospitalCreatedEvent.Email,
            UserId = hospitalCreatedEvent.UserId
        };

        await publisher.PublishAsync("create-hospital", hospitalRegisteredIntegrationEvent);
    }
}
