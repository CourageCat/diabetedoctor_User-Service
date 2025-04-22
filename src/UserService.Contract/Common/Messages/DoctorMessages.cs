namespace UserService.Contract.Common.Messages;

public enum DoctorMessages
{
    [Message("Tạo thông tin bác sĩ thành công", "DOCTOR_001")]
    CreateDoctorSuccessfully,

    [Message("Không tìm thấy thông tin bác sĩ", "DOCTOR_002")]
    DoctorNotFoundException
}
