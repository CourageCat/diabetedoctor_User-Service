using UserService.Contract.Common.Messages;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class CreateHbA1cValueCommandHandler
    : ICommandHandler<CreateHbA1cValueCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepositoryBase<Domain.Models.PatientProfile, Guid> _patientProfileRepository;
    private readonly IRepositoryBase<Domain.Models.HealthRecord, Guid> _healthRecordRepository;
    private readonly IRepositoryBase<Domain.Models.HealthRecord, Guid> _carePlanMeasurementInstanceRepository;
    private readonly IPublisher _publisher;


    public CreateHbA1cValueCommandHandler
        (IUnitOfWork unitOfWork,
        IRepositoryBase<PatientProfile, Guid> patientProfileRepository,
        IRepositoryBase<HealthRecord, Guid> healthRecordRepository,
        IRepositoryBase<HealthRecord, Guid> carePlanMeasurementInstanceRepository,
        IPublisher publisher)
    {
        _unitOfWork = unitOfWork;
        _patientProfileRepository = patientProfileRepository;
        _healthRecordRepository = healthRecordRepository;
        _carePlanMeasurementInstanceRepository = carePlanMeasurementInstanceRepository;
        _publisher = publisher;
    }

    public async Task<Result> Handle(CreateHbA1cValueCommand command, CancellationToken cancellationToken)
    {
        var patientProfile = await _patientProfileRepository.FindSingleAsync
            (p => p.UserId == command.UserId,
            includeProperties: p => p.HealthRecords,
            cancellationToken: cancellationToken);

        if (patientProfile == null)
            return FailureFromMessage(PatientMessages.ProfileNotExist);

        var healthRecord = CreateHealthRecord(patientProfile.Id, command);

        _healthRecordRepository.Add(healthRecord);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _publisher.Publish(new HealthRecordCreatedDomainEvent(Guid.NewGuid(), healthRecord), cancellationToken);

        return Result.Success();
    }

    /// <summary>
    /// Tạo HealthRecord
    /// </summary>
    private static HealthRecord CreateHealthRecord(Guid patientId, CreateHbA1cValueCommand command)
    {
        var value = HbA1cValue.Of(command.Value);
        var measurementAt = command.MeasurementAt != null ? DateTime.SpecifyKind((DateTime)command.MeasurementAt, DateTimeKind.Utc) : DateTime.UtcNow;
        var record = HealthRecord.Create(patientId, RecordType.HbA1c, value, measuredAt: measurementAt, personNote: command.PersonNote);
        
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
