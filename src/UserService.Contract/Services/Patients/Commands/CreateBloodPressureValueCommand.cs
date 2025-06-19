namespace UserService.Contract.Services.Patients.Commands;

public record CreateBloodPressureValueCommand
    (Guid UserId, double Systolic, double Diastolic, DateTime? MeasurementAt = null) : ICommand;
