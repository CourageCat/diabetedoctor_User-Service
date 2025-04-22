namespace UserService.Contract.DTOs;

public record DoctorDto
    (Guid? Id = null,
     GenderDto? Gender = null,
    string? Specialty = null,
    int? YearOfExperience = null,
    Guid? UserId = null,
    Guid? HospitalId = null,
    UserDto? User = null,
    HospitalDto? Hospital = null);
