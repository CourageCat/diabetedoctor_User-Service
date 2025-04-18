namespace UserService.Contract.DTOs;

public record UserDto
    (Guid? Id,
    string? FullName = null,
    ImageDto? Avatar = null,
    PatientDto? Patient = null);