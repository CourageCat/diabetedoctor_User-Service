using System.ComponentModel;

namespace UserService.Contract.Enums;

public enum ExerciseFrequencyEnum
{
    [Description("Không tập")]
    None,
    [Description("1–2 lần/tuần")]
    OneToTwo,
    [Description("3–5 lần/tuần")]
    ThreeToFive,
    [Description("Hơn 5 lần/tuần")]
    MoreThanFive
}
