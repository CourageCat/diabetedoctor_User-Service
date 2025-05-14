using UserService.Contract.Services.Patient.Events;

namespace UserService.Application.UseCases.V1.Events;

public sealed class WhenPatientChangedEventHandler
    : IDomainEventHandler<PatientUpdatedEvent>
{
    private readonly IEventPublisher _publisher;

    public WhenPatientChangedEventHandler(IEventPublisher publisher)
    {
        _publisher = publisher;
    }

    public async Task Handle(PatientUpdatedEvent request, CancellationToken cancellationToken)
    {
        var patientUpdatedIntegrationEvent = new PatientUpdatedIntegrationEvent
        {
            PatientId = request.Patient.UserId.ToString(),
            IsFirstUpdate = (bool)request.Patient.IsFirstUpdate
        };
        
        await _publisher.PublishAsync(KafkaConstants.PatientTopic, patientUpdatedIntegrationEvent);
    }
}
