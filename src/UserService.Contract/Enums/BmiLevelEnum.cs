namespace UserService.Contract.Enums;

public enum BmiLevelEnum
{
    [Description("Thiếu cân")]
    Underweight,
    [Description("Bình thường")]
    Normal,
    [Description("Thừa cân")]
    Overweight,
    [Description("Béo phì độ I")]
    ObeseClass1,
    [Description("Béo phì độ II")]
    ObeseClass2,
    [Description("Béo phì độ III (nguy hiểm)")]
    ObeseClass3
}