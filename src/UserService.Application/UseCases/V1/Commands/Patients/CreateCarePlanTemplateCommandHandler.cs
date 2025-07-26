using UserService.Contract.Common.DomainErrors;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

public sealed class CreateCarePlanTemplateCommandHandler : ICommandHandler<CreateCarePlanTemplateCommand, Success>
{
    private readonly IRepositoryBase<PatientProfile, Guid> _patientRepository;
    private readonly IRepositoryBase<CarePlanMeasurementTemplate, Guid> _carePlanMeasurementRepository;

    public CreateCarePlanTemplateCommandHandler(IRepositoryBase<PatientProfile, Guid> patientRepository, IRepositoryBase<CarePlanMeasurementTemplate, Guid> carePlanMeasurementRepository)
    {
        _patientRepository = patientRepository;
        _carePlanMeasurementRepository = carePlanMeasurementRepository;
    }


    public async Task<Result<Success>> Handle(CreateCarePlanTemplateCommand command, CancellationToken cancellationToken)
    {
        var patientFound =
            await _patientRepository.AnyAsync(patient => patient.UserId == command.PatientId, cancellationToken);
        if (!patientFound)
        {
            return FailureFromMessage(PatientErrors.ProfileNotExist);
        }

        var carePlanTemplate = CreateCarePlanMeasurementTemplate(command);
        _carePlanMeasurementRepository.Add(carePlanTemplate);
        return Result.Success(new Success(CarePlanTemplateMessages.CreateCarePlanTemplateSuccessfully.GetMessage().Code, CarePlanTemplateMessages.CreateCarePlanTemplateSuccessfully.GetMessage().Message));
    }

    private CarePlanMeasurementTemplate CreateCarePlanMeasurementTemplate(CreateCarePlanTemplateCommand command)
    {
        // Convert Enum in Contract to Enum in Model
        var recordType = command.RecordType.ToEnum<RecordEnum, RecordType>();
        var period = command.Period.ToEnum<HealthCarePlanPeriodEnum,  HealthCarePlanPeriodType>();
        var subType = command.SubType.ToEnumNullable<HealthCarePlanSubTypeEnum, HealthCarePlanSubTypeType>();
        var carePlanTemplateId = Guid.NewGuid();
        var carePlanTemplate = CarePlanMeasurementTemplate.Create(carePlanTemplateId, command.PatientId, recordType, period, subType, null);
        return carePlanTemplate;
    }
    
    /// <summary>
    /// Creates a failure Result from an PatientMessages enum.
    /// </summary>
    private static Result<Success> FailureFromMessage(Error error)
    {
        return Result.Failure<Success>(error);
    }
}