namespace UserService.Contract.DTOs;

public record PatientDto(
    Guid? Id=null,
    string? FullName=null,
    string? Email=null,
    string? MedicalHistory=null,
    string? CurrentTreatment=null,
    string? DiabetesType=null,
    string? Condition=null,
    string? Treatmen=null,
    Guid? UserId = null,
    UserDto? User = null,
    BloodSugarLogDto? BloodSugarLogDto = null
);
