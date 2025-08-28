namespace UserService.Contract.EventBus.IntegrationEvents.CarePlan;

public record CarePlanNotificationScheduledIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; set; } = Guid.Empty!;
    public Guid CarePlanId { get; set; } = Guid.Empty!;
    public RecordEnum RecordType { get; set; }
    public DateTime ScheduledTime { get; set; } = default!;
    public string? FullName { get; set; }
}