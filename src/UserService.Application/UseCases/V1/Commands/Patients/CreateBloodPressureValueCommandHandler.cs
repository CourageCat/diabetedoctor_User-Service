using MediaService.Contract.Common.DomainErrors;
using UserService.Contract.Common.Constants;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class CreateBloodPressureValueCommandHandler
    : ICommandHandler<CreateBloodPressureValueCommand, Success>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepositoryBase<Domain.Models.PatientProfile, Guid> _patientProfileRepository;
    private readonly IRepositoryBase<Domain.Models.HealthRecord, Guid> _healthRecordRepository;
    private readonly IPublisher _publisher;

    public CreateBloodPressureValueCommandHandler
        (IUnitOfWork unitOfWork,
        IRepositoryBase<PatientProfile, Guid> patientProfileRepository,
        IRepositoryBase<HealthRecord, Guid> healthRecordRepository,
        IPublisher publisher)
    {
        _unitOfWork = unitOfWork;
        _patientProfileRepository = patientProfileRepository;
        _healthRecordRepository = healthRecordRepository;
        _publisher = publisher;
    }

    public async Task<Result<Success>> Handle(CreateBloodPressureValueCommand command, CancellationToken cancellationToken)
    {
        var patientProfile = await _patientProfileRepository.FindSingleAsync(p => p.UserId == command.UserId);
        if (patientProfile == null)
            return FailureFromMessage(PatientErrors.ProfileNotExist);

        var healthRecord = CreateHealthRecord(patientProfile.Id, command);
        _healthRecordRepository.Add(healthRecord);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _publisher.Publish(new HealthRecordCreatedDomainEvent(Guid.NewGuid(), healthRecord), cancellationToken);

        return Result.Success(new Success("", ""));
    }

    /// <summary>
    /// Tạo HealthRecord
    /// </summary>
    private static HealthRecord CreateHealthRecord(Guid patientId, CreateBloodPressureValueCommand command)
    {
        var value = BloodPressureValue.Of(command.Systolic, command.Diastolic, MeasurementUnits.BloodPressure.Unit);
        var measurementAt = command.MeasurementAt != null ? DateTime.SpecifyKind((DateTime)command.MeasurementAt, DateTimeKind.Utc) : DateTime.UtcNow;
        var record = HealthRecord.Create(patientId, RecordType.BloodPressure, value, measuredAt: measurementAt, personNote: command.PersonNote);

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
