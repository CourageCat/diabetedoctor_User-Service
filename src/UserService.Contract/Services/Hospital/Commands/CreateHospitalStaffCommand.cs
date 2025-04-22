namespace UserService.Contract.Services.Hospital.Commands;

public record CreateHospitalStaffCommand(string FullName, string Email, GenderDto Gender, DateTime DateOfBirth, HospitalRoleDto HospitalRole, Guid? HospitalId = null) : ICommand;
