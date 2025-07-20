namespace UserService.Contract.Common.Messages;

public enum DoctorMessages
{
    [Message("Tạo bác sĩ thành công.", "DOCTOR_01")]
    CreateDoctorSuccessfully,
    [Message("Số điện thoại đã được sử dụng.", "DOCTOR_02")]
    PhoneNumberAlreadyExists,
    [Message("Danh sách bác sĩ: ", "DOCTOR_03")]
    GetAllDoctorsSuccessfully,
    [Message("Thông tin chi tiết của bác sĩ ", "DOCTOR_04")]
    GetDoctorByIdSuccessfully,
    [Message("Không tìm thấy bác sĩ! ", "DOCTOR_05")]
    DoctorNotFoundException,
}
