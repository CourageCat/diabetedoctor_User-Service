using UserService.Domain.Abstractions.Entities;

namespace UserService.Domain.Models;

public class Doctor : DomainEntity<Guid>
{
    public string Specialty { get; set; } = default!; // Chuyên khoa
    public int YearOfExperience { get; private set; } = default!; // Số năm kinh nghiệm
    
    // Khóa ngoại và mối quan hệ 1-1 User
    public Guid UserId { get; private set; }
    public User User { get; private set; } = default!;

    // Khóa ngoại và mối quan hệ 1-1 với Bệnh viện
    public Guid HospitalId { get; private set; }
    public Hospital Hospital { get; private set; } = default!;
}
