namespace UserService.Contract.EventBus.IntegrationEvents.UserInfo;

public record UserInfoAuthCreatedIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; init; }
    public int Role { get; init; }
    public string? PhoneNumber  { get; init; }
    public string? Email { get; init; }
}