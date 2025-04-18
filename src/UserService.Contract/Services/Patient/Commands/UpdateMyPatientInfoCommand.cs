namespace UserService.Contract.Services.Patient.Commands;

public record UpdateMyPatientInfoCommand
    (Guid UserId,
    DateTime DateOfBirth,
    GenderDto GenderType,
    MedicalRecordDto? MedicalRecord = null) : ICommand;
