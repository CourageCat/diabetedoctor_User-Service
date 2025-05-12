using UserService.Contract.Services.Patient.Responses;

namespace UserService.Contract.Services.Patient.Commands;

public record UpdateMyPatientInfoCommand
    (DateTime DateOfBirth,
    GenderDto GenderType,
    BloodTypeDto BloodType,
    double Weight,
    double Height,
    DiabetesTypeDto DiabetesType,
    Guid? UserId = null,
    MedicalRecordDto? MedicalRecord = null) : ICommand<Success<GetPatientInfoResponse>>;
