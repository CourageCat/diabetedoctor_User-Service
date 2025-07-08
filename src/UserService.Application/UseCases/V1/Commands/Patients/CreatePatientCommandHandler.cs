using MediaService.Contract.Common.DomainErrors;
using UserService.Contract.Common.Messages;
using UserService.Contract.Services.Patients.Commands;

namespace UserService.Application.UseCases.V1.Commands.Patients;

/// <summary>
/// Xử lý việc tạo hồ sơ bệnh nhân từ lệnh đầu vào, bao gồm tạo thông tin bệnh nhân, tình trạng tiểu đường,
/// tiền sử bệnh nền, ghi chú sức khỏe và lưu trữ vào cơ sở dữ liệu.
/// </summary>
public sealed class CreatePatientCommandHandler : ICommandHandler<CreatePatientProfileCommand, Success>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepositoryBase<PatientProfile, Guid> _patientProfileRepo;
    private readonly IRepositoryBase<UserInfo, Guid> _userInfoRepo;

    public CreatePatientCommandHandler(IUnitOfWork unitOfWork,
        IRepositoryBase<PatientProfile, Guid> patientProfileRepo,
        IRepositoryBase<UserInfo, Guid> userInfoRepo)
    {
        _unitOfWork = unitOfWork;
        _patientProfileRepo = patientProfileRepo;
        _userInfoRepo = userInfoRepo;
    }

    public async Task<Result<Success>> Handle(CreatePatientProfileCommand command, CancellationToken cancellationToken)
    {
        // Bước 1: Kiểm tra patient profile đã có chưa
        //var exsitingUserInfo = await _userInfoRepo.AnyAsync(u => u.Id == command.UserId);
        //if(exsitingUserInfo == false)
        //    return FailureFromMessage()

        var existingPatientProfile = await _patientProfileRepo.AnyAsync(p => p.UserId == command.UserId);
        if (existingPatientProfile == true)
            return FailureFromMessage(PatientErrors.ProfileExist);

        // Bước 2: Tạo PatientProfile
        var patientProfile = CreatePatientProfileFromCommand(command);

        // Bước 3: Tạo HealthRecord (weight, note nếu có)
        var healthRecords = CreateHealthRecords(patientProfile.Id, command);

        // Bước 4: Thêm HealthRecord vào PatientProfile
        patientProfile.AddRangHealthRecords(healthRecords);

        // Bước 5: Lưu xuống Database
        _patientProfileRepo.Add(patientProfile);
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
        var gender = EnumHelper.ToEnum<GenderEnum, GenderType>(command.Gender);
        var diabetesType = EnumHelper.ToEnum<DiabetesEnum, DiabetesType>(command.Diabetes);
        var diagnosisRecency = EnumHelper.ToEnum<DiagnosisRecencyEnum, DiagnosisRecencyType>(command.DiagnosisRecency);

        var treatmentMethod = EnumHelper.ToEnumNullable<TreatmentMethodEnum, TreatmentMethodType>(command.Type2TreatmentMethod);
        var controlLevel = EnumHelper.ToEnumNullable<ControlLevelEnum, ControlLevelType>(command.ControlLevel);
        var insulinFrequency = EnumHelper.ToEnumNullable<InsulinInjectionFrequencyEnum, InsulinInjectionFrequencyType>(command.InsulinInjectionFrequency);
        var exerciseFrequency = EnumHelper.ToEnumNullable<ExerciseFrequencyEnum, ExerciseFrequencyType>(command.ExerciseFrequency);
        var eatingHabit = EnumHelper.ToEnumNullable<EatingHabitEnum, EatingHabitType>(command.EatingHabit);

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
            (Guid)command.UserId,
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
                var history = EnumHelper.ToEnum<MedicalHistoryForDiabetesEnum, MedicalHistoryForDiabetesType>(historyEnum);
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
    private static Result<Success> FailureFromMessage(Error error)
    {
        return Result.Failure<Success>(error);
    }
}