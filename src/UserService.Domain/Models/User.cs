using UserService.Domain.Abstractions.Entities;
using UserService.Domain.Enums;

namespace UserService.Domain.Models;

public class User : DomainEntity<Guid>
{
    public string Email { get; private set; } = default!; // Địa chỉ Email
    public string FullName { get; private set; } = default!; // Họ và tên
    public GenderType Gender { get; private set; } = default!; // Giới tính
    public RoleType Role { get; private set; } = default!;
    public Image Avatar { get; private set; } = default!; // Avatar
    public DateTime DateOfBirth { get;private set; } // Ngày tháng năm sinh

    // Mối quan hệ 1-1 với Doctor
    public Hospital Hospital { get; private set; } = default!;

    // Mối quan hệ 1-1 với Doctor
    public Doctor Doctor { get; private set; } = default!;

    // Mối quan hệ 1-1 với Patient
    public Patient Patient { get; private set; } = default!;

    public static User CreateWithRolePatient(Guid Id, string email, string fullName, GenderType gender, Image avatar, DateTime dateOfBirh)
    {
        return new User
        {
            Id = Id,
            Email = email,
            FullName = fullName,
            Gender = gender,
            Avatar = avatar,
            DateOfBirth = dateOfBirh,
            Role = RoleType.Patient,
            IsDeleted = false
        };
    }

    public static User CreateWithRoleDoctor(Guid Id, string email, string fullName, GenderType gender, Image avatar, DateTime dateOfBirh)
    {
        return new User
        {
            Id = Id,
            Email = email,
            FullName = fullName,
            Gender = gender,
            Avatar = avatar,
            DateOfBirth = dateOfBirh,
            Role = RoleType.Doctor,
            IsDeleted = false
        };
    }

    public static User CreateWithRoleHospital(Guid Id, string email, string fullName, GenderType gender, Image avatar, DateTime dateOfBirh)
    {
        return new User
        {
            Id = Id,
            Email = email,
            FullName = fullName,
            Gender = gender,
            Avatar = avatar,
            DateOfBirth = dateOfBirh,
            Role = RoleType.Hospital,
            IsDeleted = false
        };
    }
}