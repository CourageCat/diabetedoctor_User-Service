namespace UserService.Contract.Enums;

public enum RecordEnum
{
    [Description("Đường huyết")]
    BloodGlucose,
    
    [Description("Huyết áp")]
    BloodPressure,

    [Description("Chỉ số BMI")]
    BMI,

    [Description("Chỉ số HbA1c (đường huyết trung bình 2-3 tháng)")]
    HbA1c,

    [Description("Ghi chú")]
    Note
}
