namespace UserService.Domain.Models;

public class Hospital : DomainEntity<Guid>
{
    public string Name { get; private set; } = default!; // Tên bệnh viện
    public string Address { get; private set; } = default!; // Địa chỉ bệnh viện
    public string Description { get; private set; } = default!; // Mô tả thông tin bệnh viện
    public string ContactNumber { get; private set; } = default!; // Số điện thoại liên lạc của bệnh viện
    public DateTime EstablishedDate { get; private set; } = default!; // Ngày thành lập bệnh viện
    public string Email { get; private set; } = default!; // Địa chỉ Email của bệnh viện
    public Image Logo { get; private set; } = default!; // Logo của bệnh viện

    // Mối quan hệ 1-n với Doctor, 1 bệnh viện sẽ quản lí nhiều bác sĩ
    public ICollection<Doctor> Doctors { get; private set; } = [];

    // Mối quan hệ 1-n với Nhân viên bệnh viên(trừ bác sĩ), 1 bệnh viện sẽ quản lí nhiều nhân viên
    public ICollection<HospitalStaff> Staffs { get; private set; } = [];

    // Tạo Object Hospital
    public static Hospital Create(Guid id, string name, string email,  string address, string description, string contactNumber, DateTime establishedDate)
    {
        var logo = Image.Of("123");
        var hospital = new Hospital
        {
            Id = id,
            Name = name,
            Email = email,
            Address = address,
            ContactNumber = contactNumber,
            Description = description,
            Logo = logo,
            EstablishedDate = establishedDate,
        };

        return hospital;
    }

    public void AddStaff(HospitalStaff staff)
    {
        Staffs.Add(staff);  
    }

    public void AddDoctor(Doctor doctor)
    {
        Doctors.Add(doctor);
    }
}