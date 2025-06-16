using System.ComponentModel;

namespace UserService.Contract.Enums;

public enum TreatmentMethodEnum
{
    [Description("Tiêm Insulin")]
    InsulinInjection,

    [Description("Thuốc uống")]
    OralMedication,

    [Description("Chế độ ăn uống và tập luyện")]
    DietAndExercise
}
