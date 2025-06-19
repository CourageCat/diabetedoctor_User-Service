namespace UserService.Contract.Services.Patients.Commands;

public record CreateNoteValueCommand
    (Guid UserId, string Note, DateTime? MeasurementAt = null) : ICommand;
