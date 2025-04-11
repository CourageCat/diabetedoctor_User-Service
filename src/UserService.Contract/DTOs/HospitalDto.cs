namespace UserService.Contract.DTOs;

public record HospitalDto
   (Guid? Id,
    string? Name = "",
    string? Email = "",
    string? ContactNumber = "",
    ImageDto? Logo = null);
