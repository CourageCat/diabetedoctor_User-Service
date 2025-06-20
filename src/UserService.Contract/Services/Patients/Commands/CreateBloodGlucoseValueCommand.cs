namespace UserService.Contract.Services.Patients.Commands;

public record CreateBloodGlucoseValueCommand
    (Guid UserId, double Value, BloodGlucoseMeasureTimeEnum MeasureTime, string? PersonNote = null, DateTime? MeasurementAt = null) : ICommand;
