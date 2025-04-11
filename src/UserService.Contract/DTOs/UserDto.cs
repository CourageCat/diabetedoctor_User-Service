namespace UserService.Contract.DTOs;

public record UserDto
    (Guid? Id,
    string? Email = "",
    string? FullName = "",
    string? Gender = "",
    string? IsActive = "",
    ImageDto? Avatar = null,
    HospitalDto? Hospital = null);

