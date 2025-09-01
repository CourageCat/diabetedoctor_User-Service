namespace UserService.Contract.EventBus.IntegrationEvents.Consultation;

public record ConsultationCancelledIntegrationEvent : IntegrationEvent
{
    public Guid ReceiverUserId { get; init; }
    public Guid UserPackageId {get; init;}
};