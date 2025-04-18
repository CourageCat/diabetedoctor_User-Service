namespace UserService.Contract.Services.Doctor.Commands;

public record CreateDoctorCommand(string Email, string FullName, GenderDto Gender, string Specialty, int YearOfExperience, Guid HospitalId) : ICommand;