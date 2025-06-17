namespace UserService.Domain.Enums;

/// <summary>
/// Các loại chỉ số sức khỏe được ghi nhận trong hệ thống
/// </summary>
public enum RecordType
{
    // Đường huyết (Glucose)
    BloodGlucose,

    // Huyết áp
    BloodPressure,

    // Cân nặng
    Weight,

    // Chỉ số BMI
    BMI,

    // Chỉ số HbA1c (đường huyết trung bình trong 2–3 tháng)
    HbA1c,

    // Ghi chú mô tả tự do
    Note
}
