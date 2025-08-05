using UserService.Contract.Services.Patients.Responses;

namespace UserService.Contract.Services.Patients.Commands;

public record CreateBloodGlucoseValueCommand
    (double Value, BloodGlucoseMeasureTimeEnum MeasureTime, string? PersonNote = null, DateTime? MeasurementAt = null, Guid? UserId = null) : ICommand<Success<string>>;
