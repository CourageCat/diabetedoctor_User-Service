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
            return FailureFromMessage();

        var healthRecords = CreateHealthRecord(patientProfile.Id, command);
        if (healthRecords == null)
            throw new Exception("Da co loi he thong!");

        //patientProfile.AddHealthRecord(healthRecords);
        _healthRecordRepository.Add(healthRecords);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    /// <summary>
    /// Tạo HealthRecord
    /// </summary>
    private static HealthRecord? CreateHealthRecord(Guid patientId, CreateBloodPressureValueCommand command)
    {
        var value = BloodPressureValue.Of(command.Systolic, command.Diastolic, MeasurementUnits.BloodPressure.Unit);
        var record = HealthRecord.Create(patientId, RecordType.BloodPressure, value, measuredAt: command.MeasurementAt ?? DateTime.UtcNow);

        return record;
    }

    /// <summary>
    /// Creates a failure Result from an AuthMessages enum.
    /// </summary>
    private static Result FailureFromMessage()
    {
        //var msg = message.GetMessage();
        //return Result.Failure(new Error(msg.Code, msg.Message));
        return Result.Failure(new Error("Lỗi", "Lỗi không trùng"));
    }
}
