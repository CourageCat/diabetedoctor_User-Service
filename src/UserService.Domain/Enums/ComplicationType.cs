using System.ComponentModel;

namespace UserService.Domain.Enums;

public enum ComplicationType
{
    [Description("Biến chứng mắt (bệnh võng mạc)")]
    Eye,

    [Description("Biến chứng thận")]
    Kidney,

    [Description("Biến chứng thần kinh")]
    Nerve,

    [Description("Biến chứng tim mạch")]
    Cardiovascular,

    [Description("Biến chứng bàn chân (loét, hoại tử)")]
    Foot,

    [Description("Khác")]
    Other
}
