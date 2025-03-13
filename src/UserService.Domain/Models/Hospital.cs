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
}