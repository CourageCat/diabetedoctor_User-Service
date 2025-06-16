using System.ComponentModel;

namespace UserService.Contract.Enums;

public enum ComplicationEnum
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
