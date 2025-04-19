namespace UserService.Contract.Common.Messages;

public enum HospitalMessages
{
    [Message("Tên bệnh viện đã tồn tại", "HOSPITAL_001")]
    HospitalNameExistException,

    [Message("Tạo thông tin bệnh viện thành công", "HOSPITAL_002")]
    CreateHospitalSuccessfully,

    [Message("Bệnh viện không tồn tại", "HOSPITAL_003")]
    HospitalNotFoundException,
}
