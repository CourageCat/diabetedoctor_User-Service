namespace UserService.Contract.Services.Patients.Commands;

public record CreateHbA1cValueCommand
    (Guid UserId, double Value, string? PersonNote = null, DateTime? MeasurementAt = null) : ICommand;
