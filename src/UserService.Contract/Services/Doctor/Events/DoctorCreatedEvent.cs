namespace UserService.Contract.Services.Doctor.Events;

public record DoctorCreatedEvent(Guid Id, string? DoctorName = "", string? Avatar = "", string? Email = "", string? Password = "", string? UserId = "") : IDomainEvent;

