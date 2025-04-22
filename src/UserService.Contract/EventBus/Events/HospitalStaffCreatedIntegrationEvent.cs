namespace UserService.Contract.EventBus.Events;

public class HospitalStaffCreatedIntegrationEvent : IntegrationEvent
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string AvatarUrl { get; set; } = default!;
}