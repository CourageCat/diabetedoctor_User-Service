namespace UserService.Contract.EventBus.IntegrationEvents;

public sealed class PatientCreatedProfileIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; set; } = default!;
}