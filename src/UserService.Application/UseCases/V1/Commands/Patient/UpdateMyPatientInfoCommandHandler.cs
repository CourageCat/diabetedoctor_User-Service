using UserService.Contract.Services.Patient.Commands;
using UserService.Contract.Services.Patient.Events;
using UserService.Contract.Services.Patient.Responses;

namespace UserService.Application.UseCases.V1.Commands.Patient;

public sealed class UpdateMyPatientInfoCommandHandler
    : ICommandHandler<UpdateMyPatientInfoCommand, Success<GetPatientInfoResponse>>
{
    private readonly IRepositoryBase<Domain.Models.Patient, Guid> _patientRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublisher _publisher;

    public UpdateMyPatientInfoCommandHandler(
        IRepositoryBase<Domain.Models.Patient, Guid> patientRepository,
        IUnitOfWork unitOfWork,
        IPublisher publisher)
    {
        _patientRepository = patientRepository;
        _unitOfWork = unitOfWork;
        _publisher = publisher;
    }

    public async Task<Result<Success<GetPatientInfoResponse>>> Handle(UpdateMyPatientInfoCommand command, CancellationToken cancellationToken)
    {
        var isCreate = await FindOrCreateOrUpdatePatientAsync(command);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var patientDto = await GetPatientChangeAsync((Guid)command.UserId, false);
        var response = new GetPatientInfoResponse(patientDto);
        
        var patientUpdatedEvent = new PatientUpdatedEvent(
            Guid.NewGuid(),
            patientDto
        );

        await _publisher.Publish(patientUpdatedEvent, cancellationToken);

        return Result.Success(new Success<GetPatientInfoResponse>(
            PatientMessages.UpdatedPatientSuccessfully.GetMessage().Code,
            PatientMessages.UpdatedPatientSuccessfully.GetMessage().Message, response));
    }

    private async Task<bool> FindOrCreateOrUpdatePatientAsync(UpdateMyPatientInfoCommand command)
    {
        var patient = await _patientRepository.FindSingleAsync(
            predicate: x => x.UserId == command.UserId,
            includeProperties: x => x.MedicalRecords);

        if (patient == null)
        {
            patient = CreateNewPatient(command);
            _patientRepository.Add(patient);
            return true;
        }

        UpdatePatient(patient, command);
        _patientRepository.Update(patient);

        return false;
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
        var diabetesTypeUpdate = ValueObjectMapper.MapDiabetesType(command.DiabetesType);

        patient.UpdatePatientInformation(dateOfBirth, gender, bloodType, command.Weight, command.Height, diabetesType: diabetesTypeUpdate);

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

    // Hàm sẽ phải sửa
    private async Task<PatientDto> GetPatientChangeAsync(Guid userId, bool isFirstUpdate = true)
    {
        var patient = await _patientRepository.FindSingleAsync(
            predicate: x => x.UserId == userId,
            includeProperties: x => x.User);

        if (patient == null) throw new PatientExceptions.PatientNotFoundException();

        var genderDto = GenderTypeMapper.ToDto(patient.Gender.Value);
        var bloodTypeDto = BloodTypeMapper.ToDto(patient.BloodType.Value);
        var diabetesTypeDto = DiabetesTypeMapper.ToDto(patient.DiabetesType.Value);
        var avatarUrl = patient.User.Avatar.PublicUrl;
        var patientDto = new PatientDto
        (
            Id: patient.Id,
            Gender: genderDto,
            BloodType: bloodTypeDto,
            DiabetesType: diabetesTypeDto,
            Weight: patient.Weight,
            Height: patient.Height,
            UserId: patient.UserId,
            DateOfBirth: patient.DateOfBirth,
            IsFirstUpdate: isFirstUpdate,
            User: new UserDto(Id: patient.Id, FullName: patient.User.FullName, Avatar: new ImageDto(avatarUrl))
        );

        return patientDto;
    }
}