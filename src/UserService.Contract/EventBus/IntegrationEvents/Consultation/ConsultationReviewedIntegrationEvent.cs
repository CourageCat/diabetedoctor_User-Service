namespace UserService.Contract.EventBus.IntegrationEvents.Consultation;

public record ConsultationReviewedIntegrationEvent : IntegrationEvent
{
    public Guid DoctorId { get; set; }
    public int Rating { get; set; }
}