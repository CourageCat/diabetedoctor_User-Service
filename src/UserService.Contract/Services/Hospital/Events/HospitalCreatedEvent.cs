namespace UserService.Contract.Services.Hospital.Events;

public record HospitalCreatedEvent(Guid Id, string? HospitalName = "", string? Avatar = "", string? Email = "", string? Password = "", string? UserId = "") : IDomainEvent;
