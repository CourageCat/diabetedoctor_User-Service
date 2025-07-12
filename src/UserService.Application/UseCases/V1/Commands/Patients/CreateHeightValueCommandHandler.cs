using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class CreateHeightValueCommandHandler
    : ICommandHandler<CreateHeightValueCommand, Success>
{
    private readonly IRepositoryBase<PatientProfile, Guid> _patientProfileRepository;
    private readonly IRepositoryBase<HealthRecord, Guid> _healthRecordRepository;

    public CreateHeightValueCommandHandler
        (IRepositoryBase<PatientProfile, Guid> patientProfileRepository,
        IRepositoryBase<HealthRecord, Guid> healthRecordRepository)
    {
        _patientProfileRepository = patientProfileRepository;
        _healthRecordRepository = healthRecordRepository;
    }

    public async Task<Result<Success>> Handle(CreateHeightValueCommand command, CancellationToken cancellationToken)
    {
        var patientProfile = await _patientProfileRepository.FindSingleAsync
            (p => p.UserId == command.UserId,
            includeProperties: p => p.HealthRecords,
            cancellationToken: cancellationToken);

        if (patientProfile == null)
            return FailureFromMessage(PatientErrors.ProfileNotExist);

        var healthRecord = CreateHealthRecord(patientProfile.Id, command);

        _healthRecordRepository.Add(healthRecord);

        return Result.Success(new Success("", ""));
    }

    /// <summary>
    /// Tạo HealthRecord
    /// </summary>
    private static HealthRecord CreateHealthRecord(Guid patientId, CreateHeightValueCommand command)
    {
        var value = HeightValue.Of(command.Value);
        var measurementAt = command.MeasurementAt != null ? DateTime.SpecifyKind((DateTime)command.MeasurementAt, DateTimeKind.Utc) : DateTime.UtcNow;
        var record = HealthRecord.Create(patientId, RecordType.Height, value, measuredAt: measurementAt);
        
        return record;
    }

    /// <summary>
    /// Creates a failure Result from an PatientMessages enum.
    /// </summary>
    private static Result<Success> FailureFromMessage(Error error)
    {
        return Result.Failure<Success>(error);
    }
}
