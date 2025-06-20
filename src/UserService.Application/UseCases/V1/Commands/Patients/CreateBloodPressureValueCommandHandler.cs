using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class CreateBloodPressureValueCommandHandler
    : ICommandHandler<CreateBloodPressureValueCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepositoryBase<Domain.Models.PatientProfile, Guid> _patientProfileRepository;
    private readonly IRepositoryBase<Domain.Models.HealthRecord, Guid> _healthRecordRepository;
    
    public CreateBloodPressureValueCommandHandler
        (IUnitOfWork unitOfWork,
        IRepositoryBase<PatientProfile, Guid> patientProfileRepository,
        IRepositoryBase<HealthRecord, Guid> healthRecordRepository)
    {
        _unitOfWork = unitOfWork;
        _patientProfileRepository = patientProfileRepository;
        _healthRecordRepository = healthRecordRepository;
    }

    public async Task<Result> Handle(CreateBloodPressureValueCommand command, CancellationToken cancellationToken)
    {
        var patientProfile = await _patientProfileRepository.FindSingleAsync(p => p.UserId == command.UserId);
        if (patientProfile == null)
            return FailureFromMessage(PatientMessages.ProfileNotExist);

        var healthRecord = CreateHealthRecord(patientProfile.Id, command);

        _healthRecordRepository.Add(healthRecord);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    /// <summary>
    /// Tạo HealthRecord
    /// </summary>
    private static HealthRecord CreateHealthRecord(Guid patientId, CreateBloodPressureValueCommand command)
    {
        var value = BloodPressureValue.Of(command.Systolic, command.Diastolic, MeasurementUnits.BloodPressure.Unit);
        var record = HealthRecord.Create(patientId, RecordType.BloodPressure, value, measuredAt: command.MeasurementAt ?? DateTime.UtcNow, personNote: command.PersonNote);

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
