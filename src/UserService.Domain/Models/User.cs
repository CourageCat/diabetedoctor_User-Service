namespace UserService.Domain.Models;

public class User : DomainEntity<Guid>
{
    public string Email { get; private set; } = default!;
    public string FullName { get; private set; } = default!;
    public string Gender { get; private set; } = default!;
    public Image Avatar { get; private set; } = default!;

    public static User Create(Guid Id, string email, string fullName, string gender, Image avatar)
    {
        return new User
        {
            Id = Id,
            Email = email,
            FullName = fullName,
            Gender = gender,
            Avatar = avatar,
            IsDeleted = false
        };
    }

}