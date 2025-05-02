using UserService.Contract.Services.Patient.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patient;

public sealed class UpdateMyPatientInfoCommandHandler
    : ICommandHandler<UpdateMyPatientInfoCommand>
{
    private readonly IRepositoryBase<Domain.Models.Patient, Guid> _patientRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMyPatientInfoCommandHandler(
        IRepositoryBase<Domain.Models.Patient, Guid> patientRepository,
        IUnitOfWork unitOfWork)
    {
        _patientRepository = patientRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateMyPatientInfoCommand command, CancellationToken cancellationToken)
    {
        await FindOrCreateOrUpdatePatientAsync(command);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new Success(
            PatientMessages.UpdatedPatientSuccessfully.GetMessage().Code,
            PatientMessages.UpdatedPatientSuccessfully.GetMessage().Message));
    }

    private async Task FindOrCreateOrUpdatePatientAsync(UpdateMyPatientInfoCommand command)
    {
        var patient = await _patientRepository.FindSingleAsync(
            predicate: x => x.UserId == command.UserId,
            includeProperties: x => x.MedicalRecords);

        if (patient == null)
        {
            patient = CreateNewPatient(command);
            _patientRepository.Add(patient);
            return;
        }

        UpdatePatient(patient, command);
        _patientRepository.Update(patient);
    }

    private Domain.Models.Patient CreateNewPatient(UpdateMyPatientInfoCommand command)
    {
        var gender = ValueObjectMapper.MapGender(command.GenderType);
        var bloodType = ValueObjectMapper.MapBloodType(command.BloodType);
        var dateOfBirth = DateTime.SpecifyKind(command.DateOfBirth, DateTimeKind.Utc);
        var diabetesType = ValueObjectMapper.MapDiabetesType(command.DiabetesType);

        var patient = Domain.Models.Patient.Create(
            userId: command.UserId.Value,
            dateOfBirth: dateOfBirth,
            gender: gender,
            bloodType: bloodType,
            diabetestType: diabetesType,
            weight: command.Weight,
            height: command.Height
        );

        // Nếu có thông tin hồ sơ bệnh án thì tạo mới và gán vào
        if (command.MedicalRecord != null)
        {
            var medicalRecord = CreateMedicalRecord(command.MedicalRecord, patient.Id);
            patient.AddMedicalRecord(medicalRecord);
        }

        return patient;
    }

    private void UpdatePatient(Domain.Models.Patient patient, UpdateMyPatientInfoCommand command)
    {
        var gender = ValueObjectMapper.MapGender(command.GenderType);
        var bloodType = ValueObjectMapper.MapBloodType(command.BloodType);
        var dateOfBirth = DateTime.SpecifyKind(command.DateOfBirth, DateTimeKind.Utc);

        patient.UpdatePatientInformation(dateOfBirth, gender, bloodType, command.Weight, command.Height);

        // Nếu không có medical record thì không xử lý gì thêm
        if (command.MedicalRecord == null) return;

        // Nếu chưa có Id hồ sơ thì tạo mới
        if (command.MedicalRecord.Id == null)
        {
            var newRecord = CreateMedicalRecord(command.MedicalRecord, patient.Id);
            patient.AddMedicalRecord(newRecord);
            return;
        }
        // Tìm hồ sơ cũ và cập nhật
        var existing = patient.MedicalRecords.FirstOrDefault(r => r.Id == command.MedicalRecord.Id);
        if (existing != null)
        {
            var diabetesType = ValueObjectMapper.MapDiabetesType(command.MedicalRecord.DiabetesType);
            existing.Update(
                diabetesType,
                command.MedicalRecord.Treatment,
                command.MedicalRecord.MedicalHistory,
                command.MedicalRecord.Condition
            );
        }
    }

    private static Domain.Models.MedicalRecord CreateMedicalRecord(MedicalRecordDto dto, Guid patientId)
    {
        var diabetesType = ValueObjectMapper.MapDiabetesType(dto.DiabetesType);

        return Domain.Models.MedicalRecord.Create(
            patientId: patientId,
            diabetesType: diabetesType,
            treatment: dto.Treatment,
            medicalHistory: dto.MedicalHistory,
            condition: dto.Condition
        );
    }
}