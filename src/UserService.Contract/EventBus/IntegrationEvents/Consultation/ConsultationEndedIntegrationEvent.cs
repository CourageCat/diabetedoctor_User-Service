namespace UserService.Contract.EventBus.IntegrationEvents.Consultation;

public record ConsultationEndedIntegrationEvent : IntegrationEvent
{
    public string ConversationId { get; init; } = null!;
    public Guid DoctorId { get; init; }
    public double ConsultationFee { get; init; }
};