using UserService.Domain.Abstractions.Entities;

namespace UserService.Domain.Models;

public class BloodSugarLog : DomainEntity<Guid>
{
    public DateTime Timestamp { get; private set; } // Thời gian đo
    public double BloodSugarLevel { get; private set; } // Chỉ số đường huyết
    
    public string MeasurementType { get; private set; } = default!; // Loại đo: "Trước ăn", "Sau ăn", "Trước ngủ"
    public string Notes { get; private set; } = default!; // Ghi chú thêm (VD: "Sau bữa ăn nhiều tinh bột")
    public string MealInfo { get; private set; } = default!; // Thông tin bữa ăn (VD: "Cơm + cá + rau xanh")

    // Khóa ngoại và mối quan hệ 1-1 với Patient
    public Guid PatientId { get; private set; }
    public Patient Patient { get; private set; } = default!;
}