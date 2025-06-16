using System.ComponentModel;

namespace UserService.Domain.Enums;

public enum PregnancyWeekRangeType
{
    [Description("Dưới 12 tuần")]
    LessThan12Weeks,

    [Description("12–24 tuần")]
    From12To24Weeks,

    [Description("Hơn 24 tuần")]
    MoreThan24Weeks
}
