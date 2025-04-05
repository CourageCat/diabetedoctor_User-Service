using UserService.Domain.Abstractions.Entities;
using UserService.Domain.Enums;

namespace UserService.Domain.Models;

public class Patient : DomainEntity<Guid>
{
    public string MedicalHistory { get; private set; } = default!;  // Tiền sử bệnh
    public string CurrentTreatment { get; private set; } = default!;  // Điều trị hiện tại
    public DiabetesType DiabetesType { get; private set; } = default!; // Loại tiểu đường

    public string Condition { get;private set; } = default!; // Bệnh lý (VD: Cao huyết áp, Suy thận giai đoạn 1)
    public string Treatment { get; private set; } = default!; // Điều trị (VD: Thuốc A, Insulin)

    // Khóa ngoại User
    public Guid UserId { get; private set; }
    public User User { get; private set; } = default!;

    // Mối quan hệ 1-n với BloodSugarLogs
    public ICollection<BloodSugarLog> BloodSugarLogs { get; set; } = [];
}
