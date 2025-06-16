using System.ComponentModel;

namespace UserService.Contract.Enums;

public enum MedicalHistoryForDiabetesEnum
{
    [Description("Tăng huyết áp")]
    HYPERTENSION,

    [Description("Rối loạn mỡ máu")]
    DYSPLIPIDEMIA,

    [Description("Bệnh tim mạch (mạch vành, suy tim, nhồi máu cơ tim)")]
    CARDIOVASCULAR_DISEASE,

    [Description("Tai biến mạch máu não")]
    STROKE,

    [Description("Bệnh thận mạn")]
    CHRONIC_KIDNEY_DISEASE,

    [Description("Bệnh gan mạn tính")]
    CHRONIC_LIVER_DISEASE,

    [Description("Hen suyễn hoặc COPD")]
    ASTHMA_COPD,

    [Description("Béo phì")]
    OBESITY,

    [Description("Rối loạn tuyến giáp")]
    THYROID_DISORDER,

    [Description("Bệnh gút")]
    GOUT,

    [Description("Bệnh về mắt (bệnh võng mạc, đục thủy tinh thể...)")]
    EYE_DISEASE,

    [Description("Tổn thương thần kinh (đau, tê, mất cảm giác)")]
    NEUROPATHY,

    [Description("Trầm cảm / Rối loạn lo âu")]
    DEPRESSION,

    [Description("Bệnh tự miễn khác")]
    AUTOIMMUNE_DISEASE,

    [Description("Ung thư")]
    CANCER,

    [Description("Tiền sử hút thuốc")]
    SMOKING,

    [Description("Lạm dụng rượu bia")]
    ALCOHOL,
    
    [Description("Khác")]
    OTHER
}
