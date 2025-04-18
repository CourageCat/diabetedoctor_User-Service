namespace UserService.Contract.EventBus.Events;

public sealed class DoctorCreatedIntegrationEvent : IntegrationEvent
{
    public Guid Id { get; set; }
    public string DoctorName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string UserId { get; set; } = default!;
}