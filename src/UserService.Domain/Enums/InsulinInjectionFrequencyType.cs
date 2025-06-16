using System.ComponentModel;

namespace UserService.Domain.Enums;

public enum InsulinInjectionFrequencyType
{
    [Description("1 lần/ngày")]
    OncePerDay,

    [Description("2 lần/ngày")]
    TwicePerDay,
    
    [Description("3 lần/ngày hoặc hơn")]
    ThreeOrMorePerDay
}
