namespace UserService.Domain.Models;

public class BloodSugarLog : DomainEntity<Guid>
{
    public Guid PatientId { get; private set; }
    public Patient Patient { get; private set; } = default!; // Mối quan hệ với Patient

    public DateTime Timestamp { get; private set; } // Thời gian đo
    public double BloodSugarLevel { get; private set; } // Mức đường huyết đo được
    public string MeasurementType { get; private set; } = default!; // Loại đo: Trước ăn, Sau ăn, Trước ngủ
    public string Notes { get; private set; } = default!; // Ghi chú về tình trạng sức khỏe khi đo
    public string MealInfo { get; private set; } = default!; // Thông tin về bữa ăn trước khi đo (VD: Cơm + cá + rau)

    // Constructor để tạo mới BloodSugarLog
    public BloodSugarLog(Guid patientId, DateTime timestamp, double bloodSugarLevel, string measurementType, string notes, string mealInfo)
    {
        PatientId = patientId;
        Timestamp = timestamp;
        BloodSugarLevel = bloodSugarLevel;
        MeasurementType = measurementType;
        Notes = notes;
        MealInfo = mealInfo;
    }

    // Hàm để cập nhật BloodSugarLog
    public void Update(DateTime timestamp, double bloodSugarLevel, string measurementType, string notes, string mealInfo)
    {
        Timestamp = timestamp;
        BloodSugarLevel = bloodSugarLevel;
        MeasurementType = measurementType;
        Notes = notes;
        MealInfo = mealInfo;
    }
}