using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Doctors.Commands;

namespace UserService.Application.UseCases.V1.Commands.Doctors;

public sealed class CreateCarePlanTemplateCommandHandler : ICommandHandler<CreateCarePlanTemplateCommand, Success>
{
    private readonly IRepositoryBase<PatientProfile, Guid> _patientRepository;
    private readonly IRepositoryBase<DoctorProfile, Guid> _doctorRepository;
    private readonly IRepositoryBase<CarePlanMeasurementTemplate, Guid> _carePlanMeasurementRepository;
    private readonly IRepositoryBase<CarePlanMeasurementInstance, Guid> _carePlanMeasurementInstanceRepository;

    public CreateCarePlanTemplateCommandHandler(IRepositoryBase<PatientProfile, Guid> patientRepository, IRepositoryBase<DoctorProfile, Guid> doctorRepository, IRepositoryBase<CarePlanMeasurementTemplate, Guid> carePlanMeasurementRepository, IRepositoryBase<CarePlanMeasurementInstance, Guid> carePlanMeasurementInstanceRepository)
    {
        _patientRepository = patientRepository;
        _doctorRepository = doctorRepository;
        _carePlanMeasurementRepository = carePlanMeasurementRepository;
        _carePlanMeasurementInstanceRepository = carePlanMeasurementInstanceRepository;
    }


    public async Task<Result<Success>> Handle(CreateCarePlanTemplateCommand command, CancellationToken cancellationToken)
    {
        var patientFound =
            await _patientRepository.FindSingleAsync(patient => patient.UserId == command.PatientId, true, cancellationToken);
        if (patientFound is null)
        {
            return FailureFromMessage(PatientErrors.ProfileNotExist);
        }
        var doctorFound =
            await _doctorRepository.FindSingleAsync(patient => patient.UserId == command.DoctorId, true, cancellationToken);
        if (doctorFound is null)
        {
            return FailureFromMessage(DoctorErrors.ProfileNotExist);
        }
        
        var recordType = command.RecordType.ToEnum<RecordEnum, RecordType>();
        var duplicatedTemplate = await _carePlanMeasurementRepository.AnyAsync(
            template => template.PatientProfileId == patientFound.Id && template.RecordType == recordType && template.DoctorProfileId == doctorFound.Id &&
                        template.ScheduledAt == command.ScheduledAt, cancellationToken);
        if (duplicatedTemplate)
        {
            return FailureFromMessage(CarePlanTemplateErrors.DuplicatedCarePlanTemplate);
        }
        
        var carePlanTemplate = CreateCarePlanMeasurementTemplate(patientFound.Id, doctorFound.Id, command);
        _carePlanMeasurementRepository.Add(carePlanTemplate);
        var carePlanInstance = CreateInstanceFromTemplate(carePlanTemplate);
        if (carePlanInstance is not null)
        {
            _carePlanMeasurementInstanceRepository.Add(carePlanInstance);
        }
        return Result.Success(new Success(CarePlanTemplateMessages.CreateCarePlanTemplateSuccessfully.GetMessage().Code, CarePlanTemplateMessages.CreateCarePlanTemplateSuccessfully.GetMessage().Message));
    }

    private CarePlanMeasurementTemplate CreateCarePlanMeasurementTemplate(Guid patientId, Guid doctorId, CreateCarePlanTemplateCommand command)
    {
        // Convert Enum in Contract to Enum in Model
        var recordType = command.RecordType.ToEnum<RecordEnum, RecordType>();
        var subType = command.SubType.ToEnumNullable<HealthCarePlanSubTypeEnum, HealthCarePlanSubTypeType>();
        var carePlanTemplateId = Guid.NewGuid();
        var reason = command.Reason ?? "Bác sĩ không đưa lí do";
        var carePlanTemplate = CarePlanMeasurementTemplate.Create(carePlanTemplateId, patientId, recordType, null, command.ScheduledAt, subType, reason, doctorId);
        return carePlanTemplate;
    }
    
    private CarePlanMeasurementInstance? CreateInstanceFromTemplate(CarePlanMeasurementTemplate template)
    {
        var scheduledDate = DateTimeHelper.ToLocalTimeNow(NationEnum.VietNam).Date;
        var now = DateTime.UtcNow;
        var time = template.ScheduledAt!.Value; // TimeOnly

        var scheduledDateTime = DateTime.SpecifyKind(
            scheduledDate.Add(time.ToTimeSpan()), // cộng giờ vào ngày
            DateTimeKind.Utc
        );
            
        var scheduledDateTimeUtc = DateTimeHelper.ToUtcTime(NationEnum.VietNam, scheduledDateTime);
            
        // Nếu thời gian đo nhỏ hơn thời gian hiện tại hoặc thời gian đo chỉ hơn thời gian hiện tại dưới 30 phút thì không thêm lịch đo
        if (scheduledDateTimeUtc <= now || (scheduledDateTimeUtc - now) <= TimeSpan.FromMinutes(30))
        {
            return null;
        }
        
        var instanceId = new UuidV7().Value;
        return CarePlanMeasurementInstance.CreateFromTemplate(
            instanceId,
            template: template,
            patientProfileId: template.PatientProfileId,
            scheduledAt: scheduledDateTimeUtc
        );
        
    }
    
    /// <summary>
    /// Creates a failure Result from an PatientMessages enum.
    /// </summary>
    private static Result<Success> FailureFromMessage(Error error)
    {
        return Result.Failure<Success>(error);
    }
}