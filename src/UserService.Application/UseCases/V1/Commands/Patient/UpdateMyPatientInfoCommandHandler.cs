using UserService.Contract.Services.Patient.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patient;

public sealed class UpdateMyPatientInfoCommandHandler
    : ICommandHandler<UpdateMyPatientInfoCommand>
{
    private readonly IRepositoryBase<Domain.Models.Patient, Guid> _patientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMyPatientInfoCommandHandler(IRepositoryBase<Domain.Models.Patient, Guid> patientRepository,
        IUnitOfWork unitOfWork)
    {
        _patientRepository = patientRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateMyPatientInfoCommand command, CancellationToken cancellationToken)
    {
        await FindOrCreateOrUpdatePatientAsync(command);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new Success(PatientMessages.UpdatedPatientSuccessfully.GetMessage().Code,
            PatientMessages.UpdatedPatientSuccessfully.GetMessage().Message));
    }

    private async Task FindOrCreateOrUpdatePatientAsync(UpdateMyPatientInfoCommand command)
    {
        var patient = await _patientRepository.FindSingleAsync(
            x => x.UserId == command.UserId,
            includeProperties: x => x.MedicalRecords);

        if (patient == null)
        {
            patient = CreateNewPatient(command);
            _patientRepository.Add(patient);
        }
        else
        {
            UpdatePatient(patient, command);
            _patientRepository.Update(patient);
        }
    }

    private Domain.Models.Patient CreateNewPatient(UpdateMyPatientInfoCommand command)
    {
        var gender = MapGender(command.GenderType);

        var patient = Domain.Models.Patient.Create(
            userId: command.UserId,
            dateOfBirth: command.DateOfBirth,
            gender: gender
        );

        // Nếu medical record có dữ liệu thì sẽ tạo và thêm vào
        if (command.MedicalRecord != null)
        {
            var medicalRecord = CreateMedicalRecord(command.MedicalRecord, patient.Id);
            patient.AddMedicalRecord(medicalRecord);
        }

        return patient;
    }

    private void UpdatePatient(Domain.Models.Patient patient, UpdateMyPatientInfoCommand command)
    {
        var gender = MapGender(command.GenderType);
        patient.UpdatePatientInformation(command.DateOfBirth, gender);

        // Nếu medical record không có dữ liệu sẽ không làm gì
        if (command.MedicalRecord == null) return;

        // Nếu medical record không có id thì sẽ tạo mới
        if (command.MedicalRecord.Id == null)
        {
            var newRecord = CreateMedicalRecord(command.MedicalRecord, patient.Id);
            patient.AddMedicalRecord(newRecord);
        }
        else
        {
            var existing = patient.MedicalRecords.FirstOrDefault(r => r.Id == command.MedicalRecord.Id);
            if (existing != null)
            {
                var diabetesType = MapDiabetesType(command.MedicalRecord.DiabetesType);
                existing.Update(
                    diabetesType,
                    command.MedicalRecord.Treatment,
                    command.MedicalRecord.MedicalHistory,
                    command.MedicalRecord.Condition
                );
            }
        }
    }

    private static Domain.Models.MedicalRecord CreateMedicalRecord(MedicalRecordDto dto, Guid patientId)
    {
        var diabetesType = MapDiabetesType(dto.DiabetesType);

        return Domain.Models.MedicalRecord.Create(
            patientId: patientId,
            diabetesType: diabetesType,
            treatment: dto.Treatment,
            medicalHistory: dto.MedicalHistory,
            condition: dto.Condition
        );
    }

    private static Domain.ValueObjects.DiabetesType MapDiabetesType(DiabetesTypeDto dto)
    {
        var enumValue = DiabetesTypeMapper.ToDomain(dto);
        return Domain.ValueObjects.DiabetesType.Of(enumValue);
    }

    private static Domain.ValueObjects.Gender MapGender(GenderDto dto)
    {
        var enumValue = GenderTypeMapper.ToDomain(dto);
        return Domain.ValueObjects.Gender.Of(enumValue);
    }
}
