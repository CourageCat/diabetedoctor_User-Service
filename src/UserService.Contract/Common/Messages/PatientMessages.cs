namespace UserService.Contract.Common.Messages;
public enum PatientMessages
{
    [Message("Đã cập nhật thông tin bệnh nhân thành công", "PATIENT_001")]
    UpdatedPatientSuccessfully,

    [Message("Đã lấy thông tin bệnh nhân thành công", "PATIENT_002")]
    GetPatientSuccessfully,

    [Message("Không tìm thấy thông tin bệnh nhân", "PATIENT_003")]
    PatientNotFoundException,
}
