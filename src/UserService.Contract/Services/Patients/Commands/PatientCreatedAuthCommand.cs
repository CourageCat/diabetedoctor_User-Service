namespace UserService.Contract.Services.Patients.Commands;

public class PatientCreatedAuthCommand : ICommand<Success>
{
    public Guid UserId { get; init; }
    public string PhoneNumber { get; init; } =  string.Empty;
}