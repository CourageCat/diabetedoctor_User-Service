namespace UserService.Contract.DTOs;

public record UserDto
    (Guid? Id = null,
    string? FullName = null,
    ImageDto? Avatar = null,
    PatientDto? Patient = null);