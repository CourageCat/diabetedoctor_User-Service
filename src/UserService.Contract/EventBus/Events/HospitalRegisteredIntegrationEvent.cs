namespace UserService.Contract.EventBus.Events;

public sealed class HospitalRegisteredIntegrationEvent : IntegrationEvent
{
    public Guid Id { get; set; }
    public string HospitalName { get; set; } = default!;
    public string Avatar { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string UserId { get; set; } = default!;
}
