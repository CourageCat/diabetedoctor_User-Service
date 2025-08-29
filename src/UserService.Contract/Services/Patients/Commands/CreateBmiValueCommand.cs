namespace UserService.Contract.Services.Patients.Commands;

public record CreateBmiValueCommand
    (double Weight, double Height, DateTime? MeasurementAt = null, Guid? UserId = null, Guid? CarePlanInstanceId = null) : ICommand<Success<string>>;
