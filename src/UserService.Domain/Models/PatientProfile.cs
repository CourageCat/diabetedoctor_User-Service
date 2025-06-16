namespace UserService.Domain.Models;

public class PatientProfile : AggregateRoot<Guid>
{
    public Guid UserId { get; private set; } = default!;
    public string FullName { get; private set; } = default!;
    public DateTime DateOfBirth { get; private set; } = default!;
    public GenderType Gender { get; private set; } = default!;
    public double HeightCm { get; private set; } = default!;
    public double WeightKg { get; private set; } = default!;

    // Danh sách tiền sử bệnh nền liên quan tiểu đường
    public List<MedicalHistoryForDiabetesType> MedicalHistoryForDiabetes { get; private set; } = [];
    public DiabetesType DiabetesType { get; private set; } = default!;
    public DiagnosisInfo DiagnosisInfo { get; private set; } = default!;

    // Danh sách các bản ghi sức khỏe (đường huyết, huyết áp, HbA1c, BMI...)
    private readonly List<HealthRecord> _healthRecords = [];
    public IReadOnlyCollection<HealthRecord> HealthRecords => _healthRecords.AsReadOnly();
    
    public PatientProfile(Guid userId, string fullName, DateTime dateOfBirth, GenderType gender,
    double heightCm, double weightKg, DiabetesType diabetesType, DiagnosisInfo diagnosisInfo)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        FullName = fullName;
        DateOfBirth = dateOfBirth;
        Gender = gender;
        HeightCm = heightCm;
        WeightKg = weightKg;
        DiabetesType = diabetesType;
        DiagnosisInfo = diagnosisInfo;
    }

    // Cập nhật thông tin cơ bản
    public void UpdateBasicInfo(string fullName, DateTime dateOfBirth, GenderType gender,
        double heightCm, double weightKg)
    {
        FullName = fullName;
        DateOfBirth = dateOfBirth;
        Gender = gender;
        HeightCm = heightCm;
        WeightKg = weightKg;
    }

    // Cập nhật loại tiểu đường
    public void UpdateDiabetesType(DiabetesType diabetesType)
    {
        DiabetesType = diabetesType;
    }

    // Cập nhật thông tin chẩn đoán
    public void UpdateDiagnosisInfo(DiagnosisInfo diagnosisInfo)
    {
        DiagnosisInfo = diagnosisInfo;
    }

    // Quản lý tiền sử bệnh nền
    public void AddMedicalHistory(MedicalHistoryForDiabetesType history)
    {
        if (history == null) throw new ArgumentNullException(nameof(history));
        MedicalHistoryForDiabetes.Add(history);
    }

    public void RemoveMedicalHistory(MedicalHistoryForDiabetesType history)
    {
        if (history == null) throw new ArgumentNullException(nameof(history));
        MedicalHistoryForDiabetes.Remove(history);
    }

    // Quản lý bản ghi sức khỏe
    public void AddHealthRecord(HealthRecord record)
    {
        if (record == null) throw new ArgumentNullException(nameof(record));
        _healthRecords.Add(record);
    }
}
