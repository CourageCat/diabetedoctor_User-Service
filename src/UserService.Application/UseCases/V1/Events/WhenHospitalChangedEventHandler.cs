using UserService.Contract.Services.Hospital.Events;

namespace UserService.Application.UseCases.V1.Events;

public sealed class WhenHospitalChangedEventHandler
    : IDomainEventHandler<HospitalCreatedEvent>
{
    private readonly IEventPublisher _publisher;

    public WhenHospitalChangedEventHandler(IEventPublisher publisher)
    {
        _publisher = publisher;
    }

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

        await _publisher.PublishAsync("create-user", hospitalRegisteredIntegrationEvent);
    }
}
