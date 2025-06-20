namespace UserService.Domain.Events;

public record PatientProfileCreatedDomainEvent(Guid Id, PatientProfile PatientProfile) : IDomainEvent
{
    public static PatientProfileCreatedDomainEvent Create(PatientProfile profile, Guid? id = null)
    {
        var actualId = (id is null || id == Guid.Empty) ? Guid.NewGuid() : id.Value;
        return new PatientProfileCreatedDomainEvent(actualId, profile);
    }
}
