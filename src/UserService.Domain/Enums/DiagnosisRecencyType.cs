using System.ComponentModel;

namespace UserService.Domain.Enums;

public enum DiagnosisRecencyType
{
    [Description("Trong 3 tháng gần đây")]
    WITHIN_3_MONTHS,

    [Description("Trong 6 tháng gần đây")]
    WITHIN_6_MONTHS,

    [Description("Từ 1 năm trở lên")]
    OVER_1_YEAR
}
