namespace UserService.Contract.Common.Messages;

public enum DoctorMessages
{
    [Message("Tạo bác sĩ thành công.", "doctor_01")]
    CreateDoctorSuccessfully,
    [Message("Danh sách bác sĩ: ", "doctor_02")]
    GetAllDoctorsSuccessfully,
    [Message("Thông tin chi tiết của bác sĩ ", "doctor_03")]
    GetDoctorByIdSuccessfully,
    
    [Message("Số điện thoại đã được sử dụng!", "doctor_error_01")]
    PhoneNumberAlreadyExists,
    [Message("Không tìm thấy bác sĩ nào!", "doctor_error_02")]
    DoctorsNotFound,
    [Message("Không tìm thấy bác sĩ!", "doctor_error_03")]
    DoctorNotFound,
}
