namespace UserService.Contract.Services.Patient.Events;

public record PatientUpdatedEvent(Guid Id, PatientDto Patient) : IDomainEvent;
