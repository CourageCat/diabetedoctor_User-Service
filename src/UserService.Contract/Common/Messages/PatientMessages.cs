namespace UserService.Contract.Common.Messages;

public enum PatientMessages
{
    [Message("Hồ sơ đã tồn tại.", "PATIENT_01")]
    ProfileExist,

    [Message("Tạo hồ sơ thành công", "PATIENT_02")]
    CreateProfileSuccessfully,

    [Message("Hồ sơ không tồn tại.", "PATIENT_03")]
    ProfileNotExist,

    [Message("Chỉ số đã được cập nhật rồi", "PATIENT_04")]
    HealthRecordExist,
    
    [Message("Chi tiết hồ sơ: ", "PATIENT_02")]
    GetPatientProfileSuccessfully,
}
