namespace UserService.Contract.DTOs;

public record PatientDto(
    Guid? Id=null,
    GenderDto? Gender=null,
    BloodTypeDto? BloodType=null,
    DiabetesTypeDto? DiabetesType = null,
    double? Weight = null,
    double? Height = null,
    Guid? UserId = null,
    DateTime? DateOfBirth = null,
    bool? IsFirstUpdate = null,
    UserDto? User = null
);
