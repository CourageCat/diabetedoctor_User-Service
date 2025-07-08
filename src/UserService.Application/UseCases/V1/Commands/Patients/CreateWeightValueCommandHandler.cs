using MediaService.Contract.Common.DomainErrors;
using UserService.Contract.Common.Messages;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class CreateWeightValueCommandHandler
    : ICommandHandler<CreateWeightValueCommand, Success>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepositoryBase<Domain.Models.PatientProfile, Guid> _patientProfileRepository;
    private readonly IRepositoryBase<Domain.Models.HealthRecord, Guid> _healthRecordRepository;

    public CreateWeightValueCommandHandler
        (IUnitOfWork unitOfWork,
        IRepositoryBase<PatientProfile, Guid> patientProfileRepository,
        IRepositoryBase<HealthRecord, Guid> healthRecordRepository)
    {
        _unitOfWork = unitOfWork;
        _patientProfileRepository = patientProfileRepository;
        _healthRecordRepository = healthRecordRepository;
    }

    public async Task<Result<Success>> Handle(CreateWeightValueCommand command, CancellationToken cancellationToken)
    {
        var patientProfile = await _patientProfileRepository.FindSingleAsync
            (p => p.UserId == command.UserId,
            includeProperties: p => p.HealthRecords,
            cancellationToken: cancellationToken);

        if (patientProfile == null)
            return FailureFromMessage(PatientErrors.ProfileNotExist);

        var healthRecord = CreateHealthRecord(patientProfile.Id, command);

        _healthRecordRepository.Add(healthRecord);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new Success("", ""));
    }

    /// <summary>
    /// Tạo HealthRecord
    /// </summary>
    private static HealthRecord CreateHealthRecord(Guid patientId, CreateWeightValueCommand command)
    {
        var value = WeightValue.Of(command.Value);
        var measurementAt = command.MeasurementAt != null ? DateTime.SpecifyKind((DateTime)command.MeasurementAt, DateTimeKind.Utc) : DateTime.UtcNow;
        var record = HealthRecord.Create(patientId, RecordType.Weight, value, measuredAt: measurementAt);
        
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
