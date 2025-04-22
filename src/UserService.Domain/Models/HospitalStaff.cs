namespace UserService.Domain.Models;

public class HospitalStaff : DomainEntity<Guid>
{
    // Thông tin của nhân viên
    public DateTime DateOfBirth { get; private set; } // Ngày tháng năm sinh
    public Gender Gender { get; private set; } = default!; // Giới tính
    public HospitalRole HospitalRole { get; private set; } = default!; // Quyền của nhân viên

    // Liên kết với User
    public Guid UserId { get; private set; }
    public User User { get; private set; } = default!;

    // Liên kết với Bệnh viện
    public Guid HospitalId { get; private set; }
    public Hospital Hospital { get; private set; } = default!;

    public static HospitalStaff Create(DateTime dateOfBirth, Gender gender, HospitalRole role)
    {
        var hospitalStaffEntity = new HospitalStaff
        {
            Gender = gender,
            DateOfBirth = dateOfBirth,
            HospitalRole = role
        };

        return hospitalStaffEntity;
    }
}