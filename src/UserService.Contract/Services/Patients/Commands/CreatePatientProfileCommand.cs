namespace UserService.Contract.Services.Patients.Commands;

/// <summary>
/// Command tạo mới hồ sơ bệnh nhân tiểu đường, bao gồm thông tin cá nhân, chẩn đoán, điều kiện điều trị và tiền sử.
/// </summary>
public record CreatePatientProfileCommand(
    // Thông tin cơ bản
    Guid UserId,
    string FullName,
    DateTime DateOfBirth,
    GenderEnum Gender,
    double HeightCm,
    double WeightKg,
    DiabetesEnum Diabetes,

    // Thông tin chẩn đoán
    DiagnosisRecencyEnum DiagnosisRecency,
    int? Year = null,

    // Tình trạng điều trị hiện tại
    TreatmentMethodEnum? Type2TreatmentMethod = null,
    ControlLevelEnum? ControlLevel = null,
    InsulinInjectionFrequencyEnum? InsulinInjectionFrequency = null,
    List<ComplicationEnum>? Complications = null,
    string? OtherComplicationDescription = null,
    ExerciseFrequencyEnum? ExerciseFrequency = null,
    EatingHabitEnum? EatingHabit = null,
    bool? UsesAlcoholOrTobacco = null,

    // Tiền sử bệnh nền liên quan
    List<MedicalHistoryForDiabetesEnum>? MedicalHistories = null,

    // Ghi chú
    string? Note = null
) : ICommand;