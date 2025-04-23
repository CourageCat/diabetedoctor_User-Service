namespace UserService.Contract.DTOs;

public record PatientDto(
    Guid? Id=null,
    GenderDto? Gender=null,
    BloodTypeDto? BloodType=null,
    double? Weight = null,
    double? Height = null,
    Guid? UserId = null,
    UserDto? User = null
);
