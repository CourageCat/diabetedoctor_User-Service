using System.ComponentModel;

namespace UserService.Contract.Enums;

public enum EatingHabitEnum
{
    [Description("Ăn kiêng nghiêm ngặt")]
    StrictDiet,

    [Description("Ăn uống bình thường")]
    Normal,

    [Description("Thường xuyên ăn đồ ngọt, tinh bột")]
    SweetCarbHeavy
}
