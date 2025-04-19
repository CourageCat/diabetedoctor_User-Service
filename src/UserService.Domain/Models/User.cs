namespace UserService.Domain.Models;

public class User : DomainEntity<Guid>
{
    public string FullName { get; private set; } = default!; // Họ và tên
    public Image Avatar { get; private set; } = default!; // Avatar

    // Mối quan hệ 1-1 với Hospital
    public Hospital Hospital { get; private set; } = default!;

    // Mối quan hệ 1-1 với Doctor
    public Doctor Doctor { get; private set; } = default!;

    // Mối quan hệ 1-1 với Patient
    public Patient Patient { get; private set; } = default!;

    public static User Create(string fullName, Image avatar, Guid? id = null)
    {
        return new User
        {
            Id = id ?? Guid.NewGuid(),
            FullName = fullName ?? "",
            Avatar = avatar,
            IsDeleted = false,
        };
    }
}