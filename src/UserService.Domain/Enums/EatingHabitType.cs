using System.ComponentModel;

namespace UserService.Domain.Enums;

public enum EatingHabitType
{
    [Description("Ăn kiêng nghiêm ngặt")]
    StrictDiet,

    [Description("Ăn uống bình thường")]
    Normal,

    [Description("Thường xuyên ăn đồ ngọt, tinh bột")]
    SweetCarbHeavy
}
