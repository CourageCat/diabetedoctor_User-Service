using System.ComponentModel;

namespace UserService.Contract.Enums;

public enum ControlLevelEnum
{
    [Description("Kiểm soát tốt (HbA1c < 7%)")]
    GoodControl,

    [Description("Kiểm soát trung bình (HbA1c 7-8%)")]
    ModerateControl,

    [Description("Kiểm soát kém (HbA1c > 8%)")]
    PoorControl,

    [Description("Không có thông tin")]
    NoInformation
}
