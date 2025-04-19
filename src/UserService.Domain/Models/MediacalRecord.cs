namespace UserService.Domain.Models;

public class MedicalRecord : DomainEntity<Guid>
{
    public Guid PatientId { get; private set; }
    public Patient Patient { get; private set; } = default!; // Mối quan hệ với Patient

    // Thông tin bệnh lý
    public DiabetesType DiabetesType { get; private set; } // Loại tiểu đường
    public string Treatment { get; private set; } // Phương pháp điều trị
    public string MedicalHistory { get; private set; } // Tiền sử bệnh lý. Ví dụ
    public string Condition { get; private set; } // Mô tả tình trạng bệnh hiện tại. Ví dụ: Đang điều trị ổn định, bệnh lý dưới mức kiểm soát
    private MedicalRecord() { }

    private MedicalRecord(Guid id, Guid patientId, DiabetesType diabetesType, string treatment, string medicalHistory, string condition)
    {
        Id = id;
        PatientId = patientId;
        DiabetesType = diabetesType;
        Treatment = treatment;
        MedicalHistory = medicalHistory;
        Condition = condition;
    }

    public static MedicalRecord Create(Guid patientId, DiabetesType diabetesType, string treatment, string medicalHistory, string condition, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(medicalHistory)) throw new ArgumentException("Medical history is required");
        if (string.IsNullOrWhiteSpace(treatment)) throw new ArgumentException("Treatment is required");
        if (string.IsNullOrWhiteSpace(condition)) throw new ArgumentException("Condition is required");

        return new MedicalRecord(id ?? Guid.NewGuid(), patientId, diabetesType, treatment, medicalHistory, condition);
    }

    public void Update(DiabetesType diabetesType, string treatment, string medicalHistory, string condition)
    {
        DiabetesType = diabetesType;
        Treatment = treatment;
        MedicalHistory = medicalHistory;
        Condition = condition;
    }
}