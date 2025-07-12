namespace UserService.Contract.Common.Messages;

public enum HospitalStaffMessage
{
    [Message("Không tìm thấy nhân viên bệnh viện này!", "hospital_staff_01")]
    HospitalStaffNotFoundException,
}