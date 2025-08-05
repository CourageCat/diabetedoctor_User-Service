using UserService.Contract.Services.Patients.Responses;

namespace UserService.Contract.Services.Patients.Commands;

public record CreateBloodPressureValueCommand
    (double Systolic, double Diastolic, string? PersonNote = null, DateTime? MeasurementAt = null, Guid? UserId = null) : ICommand<Success<string>>;
