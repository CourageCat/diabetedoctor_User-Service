using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

/// <summary>
/// Xử lý việc tạo hồ sơ bệnh nhân từ lệnh đầu vào, bao gồm tạo thông tin bệnh nhân, tình trạng tiểu đường,
/// tiền sử bệnh nền, ghi chú sức khỏe và lưu trữ vào cơ sở dữ liệu.
/// </summary>
public sealed class CreatePatientCommandHandler : ICommandHandler<CreatePatientProfileCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepositoryBase<PatientProfile, Guid> _patientProfileRepository;

    public CreatePatientCommandHandler(IUnitOfWork unitOfWork,
        IRepositoryBase<PatientProfile, Guid> patientProfileRepository)
    {
        _unitOfWork = unitOfWork;
        _patientProfileRepository = patientProfileRepository;
    }
    
    public async Task<Result> Handle(CreatePatientProfileCommand command, CancellationToken cancellationToken)
    {
        // Bước 1: Kiểm tra patient profile đã có chưa
        var existingPatientProfile = await _patientProfileRepository.AnyAsync(p => p.UserId == command.UserId);
        if (existingPatientProfile == true)
            return FailureFromMessage(PatientMessages.ProfileExist);

        // Bước 2: Tạo PatientProfile
        var patientProfile = CreatePatientProfileFromCommand(command);

        // Bước 3: Tạo HealthRecord (weight, note nếu có)
        var healthRecords = CreateHealthRecords(patientProfile.Id, command);

        // Bước 4: Thêm HealthRecord vào PatientProfile
        patientProfile.AddRangHealthRecords(healthRecords);

        // Bước 5: Lưu xuống Database
        _patientProfileRepository.Add(patientProfile);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Bước 6: Trả về kết quả thành công
        return Result.Success(new Success(
            PatientMessages.CreateProfileSuccessfully.GetMessage().Code,
            PatientMessages.CreateProfileSuccessfully.GetMessage().Message));
    }

    /// <summary>
    /// Tạo patientProfile
    /// </summary>
    private PatientProfile CreatePatientProfileFromCommand(CreatePatientProfileCommand command)
    {
        var dateOfBirth = DateTime.SpecifyKind(command.DateOfBirth, DateTimeKind.Utc);

        // Chuyển đổi các enum từ command sang domain enum
        var gender = EnumMapper.ToEnum<GenderEnum, GenderType>(command.Gender);
        var diabetesType = EnumMapper.ToEnum<DiabetesEnum, DiabetesType>(command.Diabetes);
        var diagnosisRecency = EnumMapper.ToEnum<DiagnosisRecencyEnum, DiagnosisRecencyType>(command.DiagnosisRecency);

        var treatmentMethod = EnumMapper.ToEnumNullable<TreatmentMethodEnum, TreatmentMethodType>(command.Type2TreatmentMethod);
        var controlLevel = EnumMapper.ToEnumNullable<ControlLevelEnum, ControlLevelType>(command.ControlLevel);
        var insulinFrequency = EnumMapper.ToEnumNullable<InsulinInjectionFrequencyEnum, InsulinInjectionFrequencyType>(command.InsulinInjectionFrequency);
        var exerciseFrequency = EnumMapper.ToEnumNullable<ExerciseFrequencyEnum, ExerciseFrequencyType>(command.ExerciseFrequency);
        var eatingHabit = EnumMapper.ToEnumNullable<EatingHabitEnum, EatingHabitType>(command.EatingHabit);

        // Chuyển đổi danh sách biến chứng (nếu có)
        var complications = command.Complications?
            .Select(c => c.ToEnum<ComplicationEnum, ComplicationType>())
            .ToList();

        // Tạo các value object diagnosisInfo, diabetesCondition
        var diagnosisInfo = DiagnosisInfo.Of(diagnosisRecency, command.Year);

        var diabetesCondition = DiabetesCondition.Of(
            diabetesType,
            insulinFrequency,
            treatmentMethod,
            controlLevel,
            complications?.Any() ?? false,
            complications,
            command.OtherComplicationDescription,
            exerciseFrequency,
            eatingHabit,
            command.UsesAlcoholOrTobacco
        );

        // Tạo PatientProfile aggregate root
        var patientProfile = PatientProfile.Create(
            command.UserId,
            command.FullName,
            dateOfBirth,
            gender,
            diabetesType,
            diagnosisInfo,
            diabetesCondition
        );

        // Thêm tiền sử bệnh nền (nếu có)
        if (command.MedicalHistories?.Any() == true)
        {
            foreach (var historyEnum in command.MedicalHistories)
            {
                var history = EnumMapper.ToEnum<MedicalHistoryForDiabetesEnum, MedicalHistoryForDiabetesType>(historyEnum);
                patientProfile.AddMedicalHistory(history);
            }
        }

        return patientProfile;
    }

    /// <summary>
    /// Tạo HealthRecord
    /// </summary>
    private static List<HealthRecord> CreateHealthRecords(Guid patientId, CreatePatientProfileCommand command)
    {
        // Tạo cân nặng
        var weightValue = WeightValue.Of(command.WeightKg);
        var weightRecord = HealthRecord.Create(patientId, RecordType.Weight, weightValue, DateTime.UtcNow);

        // Tạo chiều cao
        var heightValue = HeightValue.Of(command.HeightCm);
        var heightRecord = HealthRecord.Create(patientId, RecordType.Height, heightValue, DateTime.UtcNow);

        return [weightRecord, heightRecord];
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