namespace UserService.Contract.Services.Patients.Commands;

public record CreateWeightValueCommand
    (Guid UserId, double Value, DateTime? MeasurementAt = null) : ICommand;
