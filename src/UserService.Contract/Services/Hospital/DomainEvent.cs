namespace UserService.Contract.Services.Hospital;

public record HospitalCreatedEvent(Guid Id) : IDomainEvent;
