namespace UserService.Contract.DTOs;

public record HospitalDto
    (string? Name = null,
    string? Address = null,
    string? Description = null,
    DateTime? EstablishedDate = null,
    string? Email = null,
    ImageDto? Logo = null,
    int? HospitalSize = null,
    int? DoctorSize = null);