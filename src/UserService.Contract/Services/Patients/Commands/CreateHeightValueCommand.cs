namespace UserService.Contract.Services.Patients.Commands;

public record CreateHeightValueCommand
    (Guid UserId, double Value, DateTime? MeasurementAt = null) : ICommand;
