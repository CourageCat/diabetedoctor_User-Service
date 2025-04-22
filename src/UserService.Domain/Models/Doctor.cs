namespace UserService.Domain.Models;

public class Doctor : DomainEntity<Guid>
{
    // Thông tin về bác sĩ
    public Gender Gender { get; private set; } = default!; // Giới tính
    public string Specialty { get; set; } = default!; // Chuyên khoa
    public int YearOfExperience { get; private set; } = default!; // Số năm kinh nghiệm
    
    // Khóa ngoại và mối quan hệ 1-1 User
    public Guid UserId { get; private set; }
    public User User { get; private set; } = default!;

    // Khóa ngoại và mối quan hệ 1-1 với Bệnh viện
    public Guid HospitalId { get; private set; }
    public Hospital Hospital { get; private set; } = default!;

    public static Doctor Create(string specialty, int yearOfExperience, Gender gender, Guid? id = null)
    {
        var doctor = new Doctor
        {
            Id = id ?? Guid.NewGuid(),
            Gender = gender,
            Specialty = specialty,
            YearOfExperience = yearOfExperience,
            IsDeleted = false,
        };

        return doctor;
    }
}
