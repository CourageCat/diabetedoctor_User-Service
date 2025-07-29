namespace UserService.Contract.EventBus.IntegrationEvents.UserInfo;

public record UserChangedAvatarIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; init; }
    public string Avatar { get; init; } = null!;
}