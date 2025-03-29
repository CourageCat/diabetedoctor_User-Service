namespace UserService.Contract.EventBus.Events;

public class TodoExampleIntegrationEvent : IntegrationEvent
{
    public Guid Id { get; set; }
    public string Example { get; set; } = default!;
}
