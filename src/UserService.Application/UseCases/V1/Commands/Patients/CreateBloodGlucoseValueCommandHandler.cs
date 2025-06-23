using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class CreateBloodGlucoseValueCommandHandler
    : ICommandHandler<CreateBloodGlucoseValueCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepositoryBase<Domain.Models.PatientProfile, Guid> _patientProfileRepository;
    private readonly IRepositoryBase<Domain.Models.HealthRecord, Guid> _healthRecordRepository;
    private readonly IRepositoryBase<Domain.Models.CarePlanMeasurementInstance, Guid> _carePlanMeasurementInstanceRepository;
    private readonly IPublisher _publisher;
    public CreateBloodGlucoseValueCommandHandler
        (IUnitOfWork unitOfWork,
        IRepositoryBase<PatientProfile, Guid> patientProfileRepository,
        IRepositoryBase<HealthRecord, Guid> healthRecordRepository,
        IRepositoryBase<CarePlanMeasurementInstance, Guid> carePlanMeasurementInstanceRepository,
        IPublisher publisher)
    {
        _unitOfWork = unitOfWork;
        _patientProfileRepository = patientProfileRepository;
        _healthRecordRepository = healthRecordRepository;
        _carePlanMeasurementInstanceRepository = carePlanMeasurementInstanceRepository;
        _publisher = publisher;
    }

    public async Task<Result> Handle(CreateBloodGlucoseValueCommand command, CancellationToken cancellationToken)
    {
        var patientProfile = await _patientProfileRepository.FindSingleAsync
            (p => p.UserId == command.UserId,
            includeProperties: p => p.HealthRecords,
            cancellationToken: cancellationToken);

        if (patientProfile == null)
            return FailureFromMessage(PatientMessages.ProfileNotExist);

        var healthRecord = CreateHealthRecord(patientProfile.Id, command);
        Console.WriteLine(healthRecord.PatientProfileId);
        _healthRecordRepository.Add(healthRecord);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var measuredAtUtc = healthRecord.MeasuredAt.Kind == DateTimeKind.Utc
            ? healthRecord.MeasuredAt
            : DateTime.SpecifyKind(healthRecord.MeasuredAt, DateTimeKind.Utc);

        var from = measuredAtUtc.AddHours(-1);
        var to = measuredAtUtc.AddHours(1);

        var carePlanInstance = await _carePlanMeasurementInstanceRepository.AnyAsync(x =>
                    x.PatientProfileId == patientProfile.Id &&
                    x.RecordType == RecordType.BloodGlucose &&
                    x.ScheduledAt >= from &&
                    x.ScheduledAt <= to &&
                    !x.IsCompleted);

        if (carePlanInstance == true)
            await _publisher.Publish(new HealthRecordCreatedDomainEvent(Guid.NewGuid(), healthRecord), cancellationToken);

        return Result.Success();
    }

    /// <summary>
    /// Tạo HealthRecord
    /// </summary>
    private static HealthRecord CreateHealthRecord(Guid patientId, CreateBloodGlucoseValueCommand command)
    {
        var measureTime = command.MeasureTime.ToEnum<BloodGlucoseMeasureTimeEnum, BloodGlucoseMeasureTimeType>();
        var value = BloodGlucoseValue.Of(command.Value, measureTime);
        var measurementAt = command.MeasurementAt != null ? DateTime.SpecifyKind((DateTime)command.MeasurementAt, DateTimeKind.Utc) : DateTime.UtcNow;
        var record = HealthRecord.Create(patientId, RecordType.BloodGlucose, value, measuredAt: measurementAt, personNote: command.PersonNote);

        return record;
    }

    /// <summary>
    /// Creates a failure Result from an PatientMessages enum.
    /// </summary>
    private static Result FailureFromMessage(PatientMessages message)
    {
        var msg = message.GetMessage();
        return Result.Failure(new Error(msg.Code, msg.Message));
    }
}
