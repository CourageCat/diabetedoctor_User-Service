namespace UserService.Contract.Services.Hospital.Events;

public record HospitalStaffCreatedEvent(Guid Id, string? FullName = "", string? Avatar = "", string? Email = "", string? Password = "", string? UserId = "") : IDomainEvent;
