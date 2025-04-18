namespace UserService.Domain.Models;

public class Patient : DomainEntity<Guid>
{
    // Thông tin của bệnh nhân
    public DateTime DateOfBirth { get; private set; } // Ngày tháng năm sinh
    public Gender Gender { get; private set; } = default!; // Giới tính

    // Liên kết với User
    public Guid UserId { get; private set; }
    public User User { get; private set; } = default!;

    // Danh sách MedicalRecord để lưu trữ các bản ghi y tế
    public List<MedicalRecord> MedicalRecords { get; private set; } = [];

    public static Patient Create(Guid userId, DateTime dateOfBirth, Gender gender, Guid? id = null)
    {
        return new Patient
        {
            Id = id ?? Guid.NewGuid(),
            UserId = userId,
            DateOfBirth = dateOfBirth,
            Gender = gender
        };
    }

    // Phương thức cập nhật thông tin bệnh nhân
    public void UpdatePatientInformation(DateTime dateOfBirth, Gender gender)
    {
        DateOfBirth = dateOfBirth;
        Gender = gender;
    }

    // Phương thức thêm bản ghi y tế
    public void AddMedicalRecord(MedicalRecord medicalRecord)
    {
        MedicalRecords.Add(medicalRecord);
    }
}