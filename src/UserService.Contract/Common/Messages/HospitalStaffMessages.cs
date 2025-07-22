namespace UserService.Contract.Common.Messages;

public enum HospitalStaffMessages
{
    [Message("Không tìm thấy nhân viên bệnh viện này!", "hospital_staff_error_01")]
    HospitalStaffNotFound,
}