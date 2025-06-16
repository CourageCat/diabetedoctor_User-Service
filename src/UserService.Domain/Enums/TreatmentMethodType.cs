using System.ComponentModel;

namespace UserService.Domain.Enums;

public enum TreatmentMethodType
{
    [Description("Tiêm Insulin")]
    InsulinInjection,

    [Description("Thuốc uống")]
    OralMedication,

    [Description("Chế độ ăn uống và tập luyện")]
    DietAndExercise
}
