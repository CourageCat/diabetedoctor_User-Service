namespace UserService.Contract.Services.Patients.Commands;

public record CreateBloodPressureValueCommand
    (Guid UserId, double Systolic, double Diastolic, string? PersonNote = null, DateTime? MeasurementAt = null) : ICommand;
