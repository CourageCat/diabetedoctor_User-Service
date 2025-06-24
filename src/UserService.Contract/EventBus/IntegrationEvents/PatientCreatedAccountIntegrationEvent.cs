namespace UserService.Contract.EventBus.IntegrationEvents;

public sealed class PatientCreatedAccountIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; set; } = default!;
    public string? FullName { get; set; }
}