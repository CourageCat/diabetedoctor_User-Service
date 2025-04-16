using UserService.Contract.Common.Constant;
using UserService.Contract.Services.Doctor.Events;

namespace UserService.Application.UseCases.V1.Events;

public sealed class WhenDoctorChangedEventHandler
    : IDomainEventHandler<DoctorCreatedEvent>
{
    private readonly IEventPublisher _publisher;

    public WhenDoctorChangedEventHandler(IEventPublisher publisher)
    {
        _publisher = publisher;
    }

    public async Task Handle(DoctorCreatedEvent request, CancellationToken cancellationToken)
    {
        // Gửi event đi sang auth service để tạo tài khoản
        var doctorCreatedIntegrationEvent = new DoctorCreatedIntegrationEvent
        {
            Id = Guid.NewGuid(),
            DoctorName = request.DoctorName,
            Password = request.Password,
            Email = request.Email,
            UserId = request.UserId
        };

        await _publisher.PublishAsync(KafkaConstants.UserChangedTopic, doctorCreatedIntegrationEvent, "user-service");
    }
}