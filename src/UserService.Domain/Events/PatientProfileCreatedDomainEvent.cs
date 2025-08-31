using UserService.Contract.Services.Patients.Commands;

namespace UserService.Domain.Events;

public record PatientProfileCreatedDomainEvent(Guid Id, Guid UserId, string FullName, Guid PatientId, CreatePatientProfileCommand PatientProfile) : IDomainEvent
{
    public static PatientProfileCreatedDomainEvent Create(CreatePatientProfileCommand patientProfile, Guid userId, string fullname, Guid patientId, Guid? id = null)
    {
        var actualId = (id is null || id == Guid.Empty) ? Guid.NewGuid() : id.Value;
        return new PatientProfileCreatedDomainEvent(actualId, userId, fullname, patientId, patientProfile);
    }
}