using UserService.Contract.Common.Constant;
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

    public async Task Handle(HospitalCreatedEvent request, CancellationToken cancellationToken)
    {
        // Gửi event đi sang auth service để tạo tài khoản
        var hospitalRegisteredIntegrationEvent = new HospitalRegisteredIntegrationEvent
        {
            Id = Guid.NewGuid(),
            HospitalName = request.HospitalName,
            Avatar = request.Avatar,
            Password = request.Password,
            Email = request.Email,
            UserId = request.UserId
        };

        await _publisher.PublishAsync(KafkaTopics.UserChanged, hospitalRegisteredIntegrationEvent, "user-service");
    }
}
