namespace UserService.Contract.Services.Doctors.Commands;

public record DeleteCarePlanTemplateCommand : ICommand<Success>
{
    public Guid PatientId { get; init; }
    public Guid Id { get; init; }
    public Guid DoctorId { get; init; }
}