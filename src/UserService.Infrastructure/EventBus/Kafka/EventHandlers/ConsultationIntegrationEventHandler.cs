using UserService.Contract.EventBus.IntegrationEvents.Consultation;
using UserService.Contract.Services.Patients.Commands;
using UserService.Contract.Services.Users;

namespace UserService.Infrastructure.EventBus.Kafka.EventHandlers;

public class ConsultationIntegrationEventHandler
    (ISender sender)
    : IIntegrationEventHandler<ConsultationBookedIntegrationEvent>
{
    public async Task Handle(ConsultationBookedIntegrationEvent @event, CancellationToken cancellationToken)
    {
        await sender.Send(new UseConsultationSessionCommand{UserId = @event.PatientId}, cancellationToken);
    }
}