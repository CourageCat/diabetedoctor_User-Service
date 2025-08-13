using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class CreateCarePlanTemplateCommandHandler : ICommandHandler<CreateCarePlanTemplateCommand, Success>
{
    private readonly IRepositoryBase<PatientProfile, Guid> _patientRepository;
    private readonly IRepositoryBase<CarePlanMeasurementTemplate, Guid> _carePlanMeasurementRepository;
    private readonly IRepositoryBase<CarePlanMeasurementInstance, Guid>  _carePlanMeasurementInstanceRepository;

    public CreateCarePlanTemplateCommandHandler(IRepositoryBase<PatientProfile, Guid> patientRepository, IRepositoryBase<CarePlanMeasurementTemplate, Guid> carePlanMeasurementRepository, IRepositoryBase<CarePlanMeasurementInstance, Guid> carePlanMeasurementInstanceRepository)
    {
        _patientRepository = patientRepository;
        _carePlanMeasurementRepository = carePlanMeasurementRepository;
        _carePlanMeasurementInstanceRepository = carePlanMeasurementInstanceRepository;
    }


    public async Task<Result<Success>> Handle(CreateCarePlanTemplateCommand command, CancellationToken cancellationToken)
    {
        var patientFound =
            await _patientRepository.FindSingleAsync(patient => patient.UserId == command.PatientId, cancellationToken);
        if (patientFound is null)
        {
            return FailureFromMessage(PatientErrors.ProfileNotExist);
        }
        
        var recordType = command.RecordType.ToEnum<RecordEnum, RecordType>();
        var period = command.Period.ToEnum<HealthCarePlanPeriodEnum,  HealthCarePlanPeriodType>();
        var duplicatedTemplate = await _carePlanMeasurementRepository.AnyAsync(
            template => template.PatientProfileId == patientFound.Id && template.RecordType == recordType &&
                        template.Period == period, cancellationToken);
        if (duplicatedTemplate)
        {
            return FailureFromMessage(CarePlanTemplateErrors.DuplicatedCarePlanTemplate);
        }
        
        var carePlanTemplate = CreateCarePlanMeasurementTemplate(patientFound.Id, command);
        _carePlanMeasurementRepository.Add(carePlanTemplate);
        var carePlanInstance = CreateInstanceFromTemplate(carePlanTemplate);
        if (carePlanInstance is not null)
        {
            _carePlanMeasurementInstanceRepository.Add(carePlanInstance);
        }
        return Result.Success(new Success(CarePlanTemplateMessages.CreateCarePlanTemplateSuccessfully.GetMessage().Code, CarePlanTemplateMessages.CreateCarePlanTemplateSuccessfully.GetMessage().Message));
    }

    private CarePlanMeasurementTemplate CreateCarePlanMeasurementTemplate(Guid patientId, CreateCarePlanTemplateCommand command)
    {
        // Convert Enum in Contract to Enum in Model
        var recordType = command.RecordType.ToEnum<RecordEnum, RecordType>();
        var period = command.Period.ToEnum<HealthCarePlanPeriodEnum,  HealthCarePlanPeriodType>();
        var subType = command.SubType.ToEnumNullable<HealthCarePlanSubTypeEnum, HealthCarePlanSubTypeType>();
        var carePlanTemplateId = Guid.NewGuid();
        var carePlanTemplate = CarePlanMeasurementTemplate.Create(carePlanTemplateId, patientId, recordType, period, subType, null);
        return carePlanTemplate;
    }
    
    private CarePlanMeasurementInstance? CreateInstanceFromTemplate(CarePlanMeasurementTemplate template)
    {
        var scheduledDate = DateTimeHelper.ToLocalTimeNow(NationEnum.VietNam).Date;
        var now = DateTime.UtcNow;
        var time = MapPeriodToTime(template.Period); // TimeOnly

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
        return CarePlanMeasurementInstance.Create(
            instanceId,
            template: template,
            patientProfileId: template.PatientProfileId,
            scheduledAt: scheduledDateTimeUtc
        );
        
    }
    
    private static TimeOnly MapPeriodToTime(HealthCarePlanPeriodType period)
    {
        return period switch
        {
            // Giờ Việt Nam
            HealthCarePlanPeriodType.Morning => new TimeOnly(5, 30),
            HealthCarePlanPeriodType.Noon => new TimeOnly(11, 30),
            HealthCarePlanPeriodType.Evening => new TimeOnly(17, 0),
            HealthCarePlanPeriodType.BeforeBreakfast => new TimeOnly(7, 0),
            HealthCarePlanPeriodType.AfterBreakfast => new TimeOnly(8, 30),
            HealthCarePlanPeriodType.BeforeLunch => new TimeOnly(11, 30),
            HealthCarePlanPeriodType.AfterLunch => new TimeOnly(13, 30),
            HealthCarePlanPeriodType.Afternoon => new TimeOnly(15, 0),
            HealthCarePlanPeriodType.BeforeDinner => new TimeOnly(17, 30),
            HealthCarePlanPeriodType.AfterDinner => new TimeOnly(20, 0),
            HealthCarePlanPeriodType.BeforeSleep => new TimeOnly(22, 30),
            _ => new TimeOnly(8, 0), // default fallback
        };
    }
    
    /// <summary>
    /// Creates a failure Result from an PatientMessages enum.
    /// </summary>
    private static Result<Success> FailureFromMessage(Error error)
    {
        return Result.Failure<Success>(error);
    }
}