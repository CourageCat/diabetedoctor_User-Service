namespace UserService.Contract.Enums;

public enum RecordEnum
{
    [Description("Cân nặng")]
    Weight,

    [Description("Chiều cao")]
    Height,

    [Description("Đường huyết")]
    BloodGlucose,
    
    [Description("Huyết áp")]
    BloodPressure,

    [Description("Chỉ số HbA1c (đường huyết trung bình 2-3 tháng)")]
    HbA1c,
    
    [Description("Chỉ số Bmi (cân nặng dựa trên cân nặng và chiều cao")]
    // Chỉ số đánh giá tình trạng cân nặng thông qua cân nặng và chiều cao
    Bmi
}
