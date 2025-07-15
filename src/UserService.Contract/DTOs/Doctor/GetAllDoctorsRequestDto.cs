namespace UserService.Contract.DTOs.Doctor;

public record GetAllDoctorsRequestDto(string? SearchContent, GenderEnum? Gender, DoctorPositionEnum? Position, Guid? HospitalStaffId, Guid? HospitalId, SortType SortType = SortType.Id);