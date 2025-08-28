namespace UserService.Contract.EventBus.IntegrationEvents.CarePlan;

public record CarePlanNotificationScheduledIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; init; }
    public Guid CarePlanId { get; init; }
    public RecordEnum RecordType { get; init; }
    public string ScheduledAt { get; init; } = default!;
}