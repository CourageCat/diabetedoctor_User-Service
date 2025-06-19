using UserService.Application.Mapping;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class CreateSingleValueCommandHandler
    : ICommandHandler<CreateSingleValueCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepositoryBase<Domain.Models.PatientProfile, Guid> _patientProfileRepository;
    private readonly IRepositoryBase<Domain.Models.HealthRecord, Guid> _healthRecordRepository;

    public CreateSingleValueCommandHandler
        (IUnitOfWork unitOfWork,
        IRepositoryBase<PatientProfile, Guid> patientProfileRepository,
        IRepositoryBase<HealthRecord, Guid> healthRecordRepository)
    {
        _unitOfWork = unitOfWork;
        _patientProfileRepository = patientProfileRepository;
        _healthRecordRepository = healthRecordRepository;
    }

    public async Task<Result> Handle(CreateSingleValueCommand command, CancellationToken cancellationToken)
    {
        var patientProfile = await _patientProfileRepository.FindSingleAsync
            (p => p.UserId == command.UserId,
            includeProperties: p => p.HealthRecords,
            cancellationToken: cancellationToken);
        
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
    private static HealthRecord? CreateHealthRecord(Guid patientId, CreateSingleValueCommand command)
    {
        var recordType = EnumMapper.ToEnum<RecordEnum, RecordType>(command.RecordType);
        if (RecordTypeUnitMapping.UnitMap.TryGetValue(recordType, out var unit))
        {
            var value = SingleValue.Of(command.Value, unit);
            var record = HealthRecord.Create(patientId, recordType, value, measuredAt: command.MeasurementAt ?? DateTime.UtcNow);
            
            return record;
        }

        return null;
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
