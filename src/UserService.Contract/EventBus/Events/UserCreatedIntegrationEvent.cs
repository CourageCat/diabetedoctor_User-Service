namespace UserService.Contract.EventBus.Events;

public class UserCreatedIntegrationEvent : IntegrationEvent
{
    public string UserId { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string AvatarUrl { get; set; } = default!;
}