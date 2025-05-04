namespace UserService.Contract.EventBus.Events;

public sealed class UserCreatedIntegrationEvent : IntegrationEvent
{
    public string UserId { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Avatar { get; set; } = default!;
}