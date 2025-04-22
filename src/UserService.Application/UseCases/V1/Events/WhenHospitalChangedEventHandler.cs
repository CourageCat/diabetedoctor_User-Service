using UserService.Contract.Services.Hospital.Events;

namespace UserService.Application.UseCases.V1.Events;

public sealed class WhenHospitalChangedEventHandler
    : IDomainEventHandler<HospitalStaffCreatedEvent>
{
    private readonly IEventPublisher _publisher;

    public WhenHospitalChangedEventHandler(IEventPublisher publisher)
    {
        _publisher = publisher;
    }

    public async Task Handle(HospitalStaffCreatedEvent request, CancellationToken cancellationToken)
    {
        // Gửi event đi sang auth service để tạo tài khoản
        var hospitalRegisteredIntegrationEvent = new HospitalStaffCreatedIntegrationEvent
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            FullName = request.FullName,
            Email = request.Email,
            Password = request.Password,
            AvatarUrl = request.Avatar,
        };

        await _publisher.PublishAsync(KafkaConstants.HospitalChangedTopic, hospitalRegisteredIntegrationEvent);
    }
}
