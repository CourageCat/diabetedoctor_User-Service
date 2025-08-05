using UserService.Contract.Services.Patients.Responses;

namespace UserService.Contract.Services.Patients.Commands;

public record CreateWeightValueCommand
    (double Value, DateTime? MeasurementAt = null, Guid? UserId = null) : ICommand<Success<string>>;
