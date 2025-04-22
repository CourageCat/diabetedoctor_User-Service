namespace UserService.Domain.Models;

public class User : DomainEntity<Guid>
{
    public string FullName { get; private set; } = default!; // Họ và tên
    public Image Avatar { get; private set; } = default!; // Avatar
    public Role Role { get; private set; } = default!; // Role
    public string Email { get; private set; } = default!; // Email

    // Mối quan hệ 1-1 với Hospital Staff
    public HospitalStaff HospitalStaff { get; private set; } = default!;

    // Mối quan hệ 1-1 với Doctor
    public Doctor Doctor { get; private set; } = default!;

    // Mối quan hệ 1-1 với Patient
    public Patient Patient { get; private set; } = default!;

    public static User Create(string fullName, Image avatar, Guid? id = null, string? email = null)
    {
        return new User
        {
            Id = id ?? Guid.NewGuid(),
            FullName = fullName ?? "",
            Avatar = avatar,
            Email = email ?? "",
            Role = Role.None,
            IsDeleted = false,
        };
    }

    public void AssignToHospitalStaff(HospitalStaff hospitalStaff)
    {
        EnsureNoOtherRole();
        HospitalStaff = hospitalStaff;
        Role = Role.HospitalStaff;
    }

    public void AssignToDoctor(Doctor doctor)
    {
        EnsureNoOtherRole();
        Doctor = doctor;
        Role = Role.Doctor;
    }

    public void AssignToPatient(Patient patient)
    {
        EnsureNoOtherRole();
        Patient = patient;
        Role = Role.Patient;
    }

    private void EnsureNoOtherRole()
    {
        if (Role != Role.None)
            throw new InvalidOperationException("User already has a role.");
    }
}