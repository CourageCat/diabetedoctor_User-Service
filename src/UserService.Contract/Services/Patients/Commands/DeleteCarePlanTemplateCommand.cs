namespace UserService.Contract.Services.Patients.Commands;

public class DeleteCarePlanTemplateCommand : ICommand<Success>
{
    public Guid PatientId { get; set; }
    public Guid Id { get; set; }
}