using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class UpdateCarePlanTemplateCommandHandler : ICommandHandler<UpdateCarePlanTemplateCommand, Success>
{
    private readonly IRepositoryBase<PatientProfile, Guid> _patientRepository;
    private readonly IRepositoryBase<CarePlanMeasurementTemplate, Guid> _carePlanMeasurementRepository;
    private readonly IRepositoryBase<CarePlanMeasurementInstance, Guid> _carePlanMeasurementInstanceRepository;

    public UpdateCarePlanTemplateCommandHandler(IRepositoryBase<PatientProfile, Guid> patientRepository, IRepositoryBase<CarePlanMeasurementTemplate, Guid> carePlanMeasurementRepository, IRepositoryBase<CarePlanMeasurementInstance, Guid> carePlanMeasurementInstanceRepository)
    {
        _patientRepository = patientRepository;
        _carePlanMeasurementRepository = carePlanMeasurementRepository;
        _carePlanMeasurementInstanceRepository = carePlanMeasurementInstanceRepository;
    }


    public async Task<Result<Success>> Handle(UpdateCarePlanTemplateCommand command, CancellationToken cancellationToken)
    {
        var patientFound =
            await _patientRepository.FindSingleAsync(patient => patient.UserId == command.PatientId, cancellationToken);
        if (patientFound is null)
        {
            return FailureFromMessage(PatientErrors.ProfileNotExist);
        }
        
        var templateFound =
            await _carePlanMeasurementRepository.FindSingleAsync(template => template.Id == command.Id, cancellationToken);
        if (templateFound is null)
        {
            return FailureFromMessage(CarePlanTemplateErrors.CarePlanTemplateNotExist);
        }

        if (templateFound.PatientProfileId != patientFound.Id)
        {
            return FailureFromMessage(CarePlanTemplateErrors.CarePlanTemplateNotBelongToPatient);
        }
        
        var recordType = command.RecordType.ToEnum<RecordEnum, RecordType>();
        var period = command.Period.ToEnum<HealthCarePlanPeriodEnum,  HealthCarePlanPeriodType>();
        var duplicatedTemplate = await _carePlanMeasurementRepository.FindSingleAsync(
            template => template.PatientProfileId == patientFound.Id && template.RecordType == recordType &&
                        template.Period == period, cancellationToken);
        // Check if the index update is duplicated but the duplicated index is different from the index in template found 
        if (duplicatedTemplate is not null)
        {
            if (recordType != templateFound.RecordType ||
                period != templateFound.Period)
            {
                return FailureFromMessage(CarePlanTemplateErrors.DuplicatedCarePlanTemplate);
            }
        }
        
        UpdateCarePlanMeasurementTemplate(templateFound, command);
        _carePlanMeasurementRepository.Update(templateFound);
        var instanceFound = await _carePlanMeasurementInstanceRepository.FindSingleAsync(instance => instance.CarePlanMeasurementTemplateId == templateFound.Id, cancellationToken);
        if (instanceFound is not null)
        {
            var isInstanceUpdated = UpdateInstanceFromTemplate(templateFound, instanceFound);
            if (!isInstanceUpdated)
            {
                _carePlanMeasurementInstanceRepository.Remove(instanceFound);
            }
        }
        return Result.Success(new Success(
            CarePlanTemplateMessages.UpdateCarePlanTemplateSuccessfully.GetMessage().Code, 
            CarePlanTemplateMessages.UpdateCarePlanTemplateSuccessfully.GetMessage().Message));
    }

    private void UpdateCarePlanMeasurementTemplate(CarePlanMeasurementTemplate template, UpdateCarePlanTemplateCommand command)
    {
        // Convert Enum in Contract to Enum in Model
        var recordType = command.RecordType.ToEnum<RecordEnum, RecordType>();
        var period = command.Period.ToEnum<HealthCarePlanPeriodEnum,  HealthCarePlanPeriodType>();
        var subType = command.SubType.ToEnumNullable<HealthCarePlanSubTypeEnum, HealthCarePlanSubTypeType>();
        template.Update(recordType, period, subType);
    }
    
    private bool UpdateInstanceFromTemplate(CarePlanMeasurementTemplate template, CarePlanMeasurementInstance instance)
    {
        var scheduledDate = DateTimeHelper.ToLocalTimeNow(NationEnum.VietNam).Date;
        var now = DateTime.UtcNow;
        var time = MapPeriodToTime(template.Period); // TimeOnly

        var scheduledDateTime = DateTime.SpecifyKind(
            scheduledDate.Add(time.ToTimeSpan()), // cộng giờ vào ngày
            DateTimeKind.Utc
        );
            
        var scheduledDateTimeUtc = DateTimeHelper.ToUtcTime(NationEnum.VietNam, scheduledDateTime);
            
        // Nếu thời gian đo nhỏ hơn thời gian hiện tại hoặc thời gian đo chỉ hơn thời gian hiện tại dưới 30 phút thì không cập nhật lịch đo
        if (scheduledDateTimeUtc <= now || (scheduledDateTimeUtc - now) <= TimeSpan.FromMinutes(30))
        {
            return false;
        }
        instance.Update(template.RecordType, template.Period, template.Subtype, scheduledDateTimeUtc);
        return true;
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
    
    private static Result<Success> FailureFromMessage(Error error)
    {
        return Result.Failure<Success>(error);
    }
}