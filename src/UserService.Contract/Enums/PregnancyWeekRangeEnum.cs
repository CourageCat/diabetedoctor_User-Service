using System.ComponentModel;

namespace UserService.Contract.Enums;

public enum PregnancyWeekRangeEnum
{
    [Description("Dưới 12 tuần")]
    LessThan12Weeks,

    [Description("12–24 tuần")]
    From12To24Weeks,

    [Description("Hơn 24 tuần")]
    MoreThan24Weeks
}
