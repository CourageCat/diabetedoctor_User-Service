namespace UserService.Contract.EventBus.IntegrationEvents.Consultation;

public record ConsultationReviewedIntegrationEvent : IntegrationEvent
{
    public Guid DoctorId { get; init; }
    public int Rating { get; init; }
}