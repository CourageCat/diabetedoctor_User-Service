namespace UserService.Contract.Services.Patients.Commands;

public record CreateSingleValueCommand
    (Guid UserId, RecordEnum RecordType, double Value, DateTime? MeasurementAt = null) : ICommand;
