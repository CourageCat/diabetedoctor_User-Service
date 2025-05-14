namespace UserService.Contract.EventBus.Events;

public class PatientUpdatedIntegrationEvent : IntegrationEvent
{
    public string PatientId { get; set; } = default!;
    public bool IsFirstUpdate { get; set; } = default!;
}