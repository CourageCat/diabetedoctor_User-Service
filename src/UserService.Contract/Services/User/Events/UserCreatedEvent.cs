namespace UserService.Contract.Services.User.Events;

public record UserCreatedEvent(Guid Id,
    string? FullName = "",
    string? Avatar = "",
    Guid? UserId = null) : IDomainEvent;
